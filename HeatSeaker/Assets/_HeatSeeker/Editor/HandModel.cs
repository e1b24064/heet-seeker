using System.Collections.Generic;
using System.Linq;
using HeatSeeker.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 手のメニューで見せる、手のひらを上に向けた右手。HandShapeの肌に骨を入れ、指を曲げられるようにする。単位はm。
    /// 原点は、物を載せる手のひらの真ん中。zが指先、yが手のひらの表の向き。
    /// </summary>
    internal static class HandModel
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Hand/";
        private const string MoverName = "Mover";
        private const string PalmName = "Palm";
        private const string LightName = "Light";

        /// <returns>MenuHandを付けた手。まだシーンに置いてあるだけの状態</returns>
        public static GameObject Build()
        {
            var root = new GameObject("MenuHand");
            Transform mover = AddChild(root.transform, MoverName, Vector3.zero, Quaternion.identity);
            Transform palm = AddChild(mover, PalmName, new Vector3(0f, 0.001f, -0.018f), Quaternion.identity);
            var hand = root.AddComponent<MenuHand>();
            UiParts.Assign(hand, "_mover", mover);
            UiParts.Assign(hand, "_palm", palm);
            Dress(root);
            return root;
        }

        /// <summary>見た目と骨だけを付け替える。動きの数字、光、物を載せる所は残す。</summary>
        public static void Dress(GameObject root)
        {
            Transform mover = root.transform.Find(MoverName);
            foreach (Transform old in mover.Cast<Transform>().Where(child => child.name != PalmName && child.name != LightName).ToList())
                Object.DestroyImmediate(old.gameObject);

            var bones = new List<Transform> { mover };
            var joints = new List<Object>();
            var bendiness = new List<float>();
            foreach (HandShape.Finger finger in HandShape.Fingers) AddBones(mover, finger, bones, joints, bendiness);
            Renderer skin = AddSkin(mover, bones);
            AddSleeve(mover);

            var hand = root.GetComponent<MenuHand>();
            UiParts.Assign(hand, "_skin", skin);
            UiParts.Assign(hand, "_map", LoadMap());
            SnowcatMenu.AssignList(hand, "_joints", joints);
            var serialized = new SerializedObject(hand);
            SerializedProperty list = serialized.FindProperty("_bendiness");
            list.arraySize = bendiness.Count;
            for (int i = 0; i < bendiness.Count; i++) list.GetArrayElementAtIndex(i).floatValue = bendiness[i];
            serialized.ApplyModifiedPropertiesWithoutUndo();

            foreach (Transform part in root.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = InventoryStage.HandLayer;
        }

        private static void AddBones(Transform mover, HandShape.Finger finger, List<Transform> bones, List<Object> joints, List<float> bendiness)
        {
            Transform parent = mover;
            Vector3 position = finger.Knuckle;
            Quaternion rotation = finger.Turn;
            for (int i = 0; i < finger.Lengths.Length; i++)
            {
                parent = AddChild(parent, $"{finger.Name}{i + 1}", position, rotation);
                bones.Add(parent);
                // 付け根は、物を載せる邪魔にならないように動かさない
                if (i > 0)
                {
                    joints.Add(parent);
                    bendiness.Add(finger.Bendiness);
                }
                position = new Vector3(0f, 0f, finger.Lengths[i]);
                rotation = Quaternion.identity;
            }
        }

        private static Renderer AddSkin(Transform mover, List<Transform> bones)
        {
            HandShape shape = HandShape.Build();
            Transform body = AddChild(mover, "Skin", Vector3.zero, Quaternion.identity);
            var mesh = new Mesh { name = "Hand" };
            mesh.SetVertices(shape.Vertices);
            mesh.SetUVs(0, shape.Uvs);
            mesh.SetNormals(shape.Normals);
            mesh.SetTriangles(shape.Triangles, 0);
            mesh.boneWeights = shape.Weights.ToArray();
            mesh.bindposes = bones.Select(bone => bone.worldToLocalMatrix * body.localToWorldMatrix).ToArray();
            mesh.RecalculateBounds();
            AssetDatabase.DeleteAsset(Folder + "Hand.asset");
            AssetDatabase.CreateAsset(mesh, Folder + "Hand.asset");

            var skin = body.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.bones = bones.ToArray();
            skin.rootBone = mover;
            skin.localBounds = mesh.bounds;
            skin.updateWhenOffscreen = true;
            // 肌の色はMenuHandが塗る
            skin.sharedMaterial = PictureMaterial.LoadOrCreate(Folder + "M_Skin.mat");
            // 目の前にある物の影が、部屋いっぱいに伸びないようにする
            skin.shadowCastingMode = ShadowCastingMode.Off;
            return skin;
        }

        // 毛糸の袖口と、厚い上着の袖
        private static void AddSleeve(Transform mover)
        {
            var mesh = new AtlasMesh();
            Vector3 thick = Vector3.up;
            mesh.Loft(new[] { P(-0.026f, -0.13f), P(-0.0255f, -0.128f), P(-0.025f, -0.098f), P(-0.0245f, -0.094f), P(-0.0245f, -0.0935f) }.Reverse().ToArray(),
                new[] { S(0.03f, 0.024f), S(0.036f, 0.029f), S(0.0355f, 0.0285f), S(0.034f, 0.027f), S(0.026f, 0.02f) }.Reverse().ToArray(), thick, 14, new Rect(0f, 0f, 1f, 0.5f));
            mesh.Loft(new[] { P(-0.03f, -0.3f), P(-0.026f, -0.13f), P(-0.0255f, -0.122f), P(-0.0255f, -0.121f) }.Reverse().ToArray(),
                new[] { S(0.062f, 0.054f), S(0.048f, 0.042f), S(0.046f, 0.04f), S(0.03f, 0.024f) }.Reverse().ToArray(), thick, 14, new Rect(0f, 0.5f, 1f, 0.5f));
            MeshRenderer sleeve = SnowcatMenu.AddPart(mover, "Sleeve", SnowcatMenu.SaveMeshAt(Folder + "Sleeve.asset", mesh), PictureMaterial.Load(Folder + "M_Sleeve.mat", Folder + "Sleeve.png", hasMipmaps: false));
            sleeve.shadowCastingMode = ShadowCastingMode.Off;
        }

        // 値をそのまま計算に使うので、色として扱わせず、プログラムから読めるようにする
        private static Texture2D LoadMap()
        {
            const string Path = Folder + "HandMap.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(Path);
            importer.sRGBTexture = false;
            importer.isReadable = true;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        }

        private static Transform AddChild(Transform parent, string name, Vector3 position, Quaternion rotation)
        {
            Transform child = new GameObject(name).transform;
            child.SetParent(parent, false);
            child.localPosition = position;
            child.localRotation = rotation;
            return child;
        }

        private static Vector3 P(float y, float z) => new Vector3(0f, y, z);

        private static Vector2 S(float width, float height) => new Vector2(width, height);
    }
}
