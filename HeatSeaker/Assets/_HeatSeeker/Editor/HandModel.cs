using System.Collections.Generic;
using System.Linq;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 手のひらを上に向けた、仮の右手を作る。輪を並べてつないだ筒を組み合わせる。単位はm。
    /// 原点は、物を載せる手のひらの真ん中。zが指先、yが手のひらの表の向き。
    /// </summary>
    internal sealed class HandModel
    {
        private const string MeshPath = "Assets/_HeatSeeker/Art/Hand/HandMeshes.asset";
        private const int Sides = 10;
        // 手首から指先までを1とした時の、指の付け根の位置
        private const float KnuckleTipness = 0.38f;
        private const float WristZ = -0.075f;
        private const float KnuckleZ = 0.056f;

        private readonly List<Transform> _joints = new List<Transform>();
        private readonly List<float> _bendiness = new List<float>();
        private readonly List<Renderer> _skin = new List<Renderer>();
        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly Material _skinMaterial;
        private readonly Material _sleeveMaterial;

        private HandModel(Material skin, Material sleeve)
        {
            _skinMaterial = skin;
            _sleeveMaterial = sleeve;
        }

        /// <returns>MenuHandを付けた手。まだシーンに置いてあるだけの状態</returns>
        public static GameObject Build(Material skin, Material sleeve)
        {
            var model = new HandModel(skin, sleeve);
            GameObject root = model.Assemble();
            model.SaveMeshes();
            return root;
        }

        private GameObject Assemble()
        {
            var root = new GameObject("MenuHand");
            Transform mover = AddChild(root.transform, "Mover", Vector3.zero, Quaternion.identity);
            Transform palm = AddChild(mover, "Palm", new Vector3(0f, 0f, -0.018f), Quaternion.identity);

            AddFlesh(mover, "PalmFlesh", Vector3.zero, Quaternion.identity,
                new Ring(-0.075f, 0.022f, 0.013f, -0.02f), new Ring(-0.06f, 0.03f, 0.018f, -0.019f),
                new Ring(-0.035f, 0.038f, 0.019f, -0.018f), new Ring(-0.01f, 0.043f, 0.018f, -0.017f),
                new Ring(0.02f, 0.045f, 0.016f, -0.016f), new Ring(0.04f, 0.044f, 0.0135f, -0.0145f),
                new Ring(0.05f, 0.04f, 0.01f, -0.0135f), new Ring(0.056f, 0.031f, 0.005f, -0.013f));
            AddFlesh(mover, "ThumbBase", new Vector3(0.024f, -0.012f, -0.02f), Quaternion.Euler(0f, 30f, 0f),
                new Ring(-0.036f, 0.006f, 0.005f), new Ring(-0.026f, 0.014f, 0.011f), new Ring(-0.008f, 0.0195f, 0.0155f),
                new Ring(0.012f, 0.0185f, 0.0155f), new Ring(0.03f, 0.013f, 0.012f), new Ring(0.04f, 0.006f, 0.006f));
            AddFlesh(mover, "Heel", new Vector3(-0.027f, -0.013f, -0.01f), Quaternion.Euler(0f, -5f, 0f),
                new Ring(-0.04f, 0.005f, 0.004f), new Ring(-0.026f, 0.012f, 0.009f), new Ring(-0.004f, 0.0155f, 0.012f),
                new Ring(0.018f, 0.013f, 0.0105f), new Ring(0.036f, 0.006f, 0.005f));
            AddFlesh(mover, "Wrist", Vector3.zero, Quaternion.identity,
                new Ring(-0.14f, 0.031f, 0.025f, -0.022f), new Ring(-0.09f, 0.029f, 0.022f, -0.021f),
                new Ring(-0.05f, 0.027f, 0.018f, -0.02f));

            // 付け根、向き、外へ開く角度、骨の長さ、太さ、曲がりやすさ
            AddFinger(mover, "Index", new Vector3(0.031f, -0.0135f, 0.044f), 6f, 6f, new[] { 0.043f, 0.027f, 0.02f }, 0.011f, 1f);
            AddFinger(mover, "Middle", new Vector3(0.0105f, -0.0135f, 0.05f), 4f, 1f, new[] { 0.047f, 0.03f, 0.021f }, 0.0113f, 1.05f);
            AddFinger(mover, "Ring", new Vector3(-0.0105f, -0.0135f, 0.047f), 6f, -4f, new[] { 0.043f, 0.028f, 0.02f }, 0.0108f, 1.1f);
            AddFinger(mover, "Little", new Vector3(-0.0305f, -0.014f, 0.038f), 8f, -10f, new[] { 0.033f, 0.022f, 0.017f }, 0.0092f, 1.15f);
            AddFinger(mover, "Thumb", new Vector3(0.034f, -0.013f, -0.012f), 16f, 48f, new[] { 0.038f, 0.03f, 0.024f }, 0.0132f, 0.5f);

            // 袖は、端が折り返して見えるように、最後の輪を内側へ戻す
            Mesh sleeve = CreateTube("Sleeve", z => 0f,
                new Ring(-0.3f, 0.06f, 0.052f, -0.03f), new Ring(-0.14f, 0.049f, 0.043f, -0.025f),
                new Ring(-0.112f, 0.05f, 0.044f, -0.025f), new Ring(-0.107f, 0.044f, 0.038f, -0.025f),
                new Ring(-0.112f, 0.036f, 0.03f, -0.024f));
            AddRenderer(AddChild(mover, "Sleeve", Vector3.zero, Quaternion.identity), sleeve, _sleeveMaterial);

            Attach(root.AddComponent<MenuHand>(), mover, palm);
            return root;
        }

        private void AddFinger(Transform parent, string name, Vector3 knuckle, float lift, float spread,
            float[] lengths, float radius, float bendiness)
        {
            Quaternion rotation = Quaternion.Euler(-lift, spread, 0f);
            Vector3 position = knuckle;
            for (int i = 0; i < lengths.Length; i++)
            {
                float length = lengths[i];
                float from = radius * (1f - 0.1f * i);
                float to = radius * (1f - 0.1f * (i + 1));
                int bone = i;
                Mesh mesh = CreateTube($"{name}{i + 1}",
                    z => Mathf.Lerp(KnuckleTipness, 1f, (bone + Mathf.InverseLerp(0f, length, z)) / lengths.Length),
                    new Ring(-0.75f * from, 0.6f * from), new Ring(-0.3f * from, 0.93f * from), new Ring(0f, from),
                    new Ring(length / 2f, (from + to) / 2f * 0.95f), new Ring(length, to),
                    new Ring(length + 0.45f * to, 0.88f * to), new Ring(length + 0.85f * to, 0.5f * to));

                Transform joint = AddChild(parent, $"{name}{i + 1}", position, rotation);
                _skin.Add(AddRenderer(joint, mesh, _skinMaterial));
                // 付け根は、物を載せる邪魔にならないように動かさない
                if (i > 0)
                {
                    _joints.Add(joint);
                    _bendiness.Add(bendiness);
                }

                // 次の骨は、この骨の先に付ける
                parent = joint;
                position = new Vector3(0f, 0f, length);
                rotation = Quaternion.identity;
            }
        }

        private void AddFlesh(Transform parent, string name, Vector3 position, Quaternion rotation, params Ring[] rings)
        {
            Mesh mesh = CreateTube(name,
                z => KnuckleTipness * Mathf.InverseLerp(WristZ, KnuckleZ, position.z + z), rings);
            _skin.Add(AddRenderer(AddChild(parent, name, position, rotation), mesh, _skinMaterial));
        }

        private static Transform AddChild(Transform parent, string name, Vector3 position, Quaternion rotation)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            child.localRotation = rotation;
            return child;
        }

        private static Renderer AddRenderer(Transform target, Mesh mesh, Material material)
        {
            target.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = target.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            // 目の前にある物の影が、部屋いっぱいに伸びないようにする
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return renderer;
        }

        /// <param name="tipnessAt">z座標から、指先への近さを決める。肌の色を塗る位置になる</param>
        private Mesh CreateTube(string name, System.Func<float, float> tipnessAt, params Ring[] rings)
        {
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            foreach (Ring ring in rings)
            {
                for (int side = 0; side < Sides; side++)
                {
                    float angle = 2f * Mathf.PI * side / Sides;
                    vertices.Add(new Vector3(ring.Width * Mathf.Cos(angle), ring.Center + ring.Height * Mathf.Sin(angle), ring.Z));
                    uv.Add(new Vector2(tipnessAt(ring.Z), (float)side / Sides));
                }
            }

            for (int start = 0; start < (rings.Length - 1) * Sides; start += Sides)
            {
                for (int side = 0; side < Sides; side++)
                {
                    int a = start + side;
                    int b = start + (side + 1) % Sides;
                    triangles.AddRange(new[] { a, b, a + Sides, b, b + Sides, a + Sides });
                }
            }
            Ring last = rings[rings.Length - 1];
            Close(vertices, uv, triangles, rings[0], 0, tipnessAt(rings[0].Z), isFront: false);
            Close(vertices, uv, triangles, last, (rings.Length - 1) * Sides, tipnessAt(last.Z), isFront: true);

            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles.ToArray(), 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _meshes.Add(mesh);
            return mesh;
        }

        // 筒の端に、ふたをする
        private static void Close(List<Vector3> vertices, List<Vector2> uv, List<int> triangles, Ring ring, int start,
            float tipness, bool isFront)
        {
            int center = vertices.Count;
            vertices.Add(new Vector3(0f, ring.Center, ring.Z));
            uv.Add(new Vector2(tipness, 0.5f));
            for (int side = 0; side < Sides; side++)
            {
                int a = start + side;
                int b = start + (side + 1) % Sides;
                triangles.AddRange(isFront ? new[] { center, a, b } : new[] { center, b, a });
            }
        }

        private void Attach(MenuHand hand, Transform mover, Transform palm)
        {
            UiParts.Assign(hand, "_mover", mover);
            UiParts.Assign(hand, "_palm", palm);
            AssignAll(hand, "_joints", _joints);
            AssignAll(hand, "_skin", _skin);

            var serialized = new SerializedObject(hand);
            SerializedProperty bendiness = serialized.FindProperty("_bendiness");
            bendiness.arraySize = _bendiness.Count;
            for (int i = 0; i < _bendiness.Count; i++) bendiness.GetArrayElementAtIndex(i).floatValue = _bendiness[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AssignAll(Object target, string field, IReadOnlyList<Object> values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty list = serialized.FindProperty(field);
            list.arraySize = values.Count;
            for (int i = 0; i < values.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // 部品の数だけファイルが増えないように、1つにまとめる
        private void SaveMeshes()
        {
            AssetDatabase.DeleteAsset(MeshPath);
            AssetDatabase.CreateAsset(_meshes[0], MeshPath);
            foreach (Mesh mesh in _meshes.Skip(1)) AssetDatabase.AddObjectToAsset(mesh, MeshPath);
            AssetDatabase.SaveAssets();
        }

        /// <summary>筒を作る輪。</summary>
        private readonly struct Ring
        {
            public readonly float Z;
            public readonly float Width;
            public readonly float Height;
            public readonly float Center;

            public Ring(float z, float width, float height, float center = 0f)
            {
                Z = z;
                Width = width;
                Height = height;
                Center = center;
            }

            public Ring(float z, float radius) : this(z, radius, radius) { }
        }
    }
}
