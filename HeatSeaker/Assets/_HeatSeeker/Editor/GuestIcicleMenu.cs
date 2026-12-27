using System.Collections.Generic;
using HeatSeeker.Guest;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace HeatSeeker.Editor
{
    /// <summary>
    /// 帽子のつばと、裂けた顎から垂れるつららを付け外しする。見比べて決めるための道具。
    /// </summary>
    public static class GuestIcicleMenu
    {
        private const string Folder = "Assets/_HeatSeeker/Art/Guest/Frost/";
        private const string StandClipPath = "Assets/_HeatSeeker/Art/Guest/Animations/Stand.anim";
        private const string ObjectName = "Icicles";
        private const string ParentName = "TornHead";
        private const int Sides = 5;

        private readonly struct Icicle
        {
            public readonly Vector3 Root;
            public readonly float Length;
            public readonly float Radius;

            public Icicle(float x, float y, float z, float length, float radius)
            {
                Root = new Vector3(x, y, z);
                Length = length;
                Radius = radius;
            }
        }

        // 長さと太さをばらばらにして、牙や飾りに見えないようにする。
        // 顔の正面には垂らさない。目の黒さが隠れると怖くなくなるため

        // 普段の頭。頭の骨から見た、帽子のつばの位置（m）
        private static readonly Icicle[] HatIcicles =
        {
            new Icicle(0.117f, 0.169f, 0.078f, 0.055f, 0.008f),
            new Icicle(0.127f, 0.167f, 0.032f, 0.105f, 0.011f),
            new Icicle(0.129f, 0.166f, -0.025f, 0.045f, 0.007f),
            new Icicle(-0.128f, 0.167f, 0.032f, 0.065f, 0.009f),
            new Icicle(-0.130f, 0.164f, -0.022f, 0.125f, 0.012f),
            new Icicle(0.091f, 0.153f, -0.117f, 0.070f, 0.009f)
        };

        // 裂けた頭。頭の中心から見た、帽子のつばと顎の縁の位置（m）
        private static readonly Icicle[] TornHeadIcicles =
        {
            new Icicle(0.108f, 0.111f, 0.066f, 0.055f, 0.008f),
            new Icicle(0.123f, 0.110f, 0.028f, 0.105f, 0.011f),
            new Icicle(0.123f, 0.104f, -0.028f, 0.045f, 0.007f),
            new Icicle(-0.122f, 0.109f, 0.028f, 0.065f, 0.009f),
            new Icicle(-0.125f, 0.104f, -0.020f, 0.125f, 0.012f),
            new Icicle(0.080f, 0.087f, -0.104f, 0.070f, 0.009f),

            new Icicle(0.012f, -0.215f, 0.050f, 0.150f, 0.013f),
            new Icicle(-0.016f, -0.213f, 0.044f, 0.085f, 0.010f),
            new Icicle(0.032f, -0.206f, 0.026f, 0.055f, 0.009f),
            new Icicle(-0.036f, -0.204f, 0.020f, 0.110f, 0.011f),
            new Icicle(0.047f, -0.190f, 0.010f, 0.045f, 0.007f)
        };

        [MenuItem("HeatSeeker/Guestのつらら/付ける")]
        private static void Add()
        {
            if (!TryFindHeads(out GuestHead guest, out Transform normalHead, out Transform tornHead)) return;

            RemoveFrom(normalHead);
            RemoveFrom(tornHead);

            // 裂けた頭の子にするので、普段の顔の時は一緒に隠れる
            Attach(tornHead, "GuestIcicles", TornHeadIcicles);
            // 頭の骨の子にするので、顔が裂けて骨が縮むと一緒に消える
            Transform hat = Attach(normalHead, "GuestHatIcicles", HatIcicles);
            AlignToUprightHead(hat, normalHead, guest);

            EditorSceneManager.MarkSceneDirty(guest.gameObject.scene);
        }

        [MenuItem("HeatSeeker/Guestのつらら/外す")]
        private static void Remove()
        {
            if (!TryFindHeads(out GuestHead guest, out Transform normalHead, out Transform tornHead)) return;

            RemoveFrom(normalHead);
            RemoveFrom(tornHead);
            EditorSceneManager.MarkSceneDirty(guest.gameObject.scene);
        }

        private static bool TryFindHeads(out GuestHead guest, out Transform normalHead, out Transform tornHead)
        {
            guest = Object.FindObjectOfType<GuestHead>();
            normalHead = guest != null ? guest.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head) : null;
            // 裂けた頭は普段は隠れているので、名前での検索ではなくGuestの子から探す
            tornHead = guest != null ? guest.transform.Find(ParentName) : null;

            bool found = normalHead != null && tornHead != null;
            if (!found) Debug.LogError("シーンに、裂けた頭を付けたGuestがいない");
            return found;
        }

        private static void RemoveFrom(Transform head)
        {
            Transform old = head.Find(ObjectName);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        }

        private static Transform Attach(Transform parent, string meshName, Icicle[] icicles)
        {
            var root = new GameObject(ObjectName);
            Undo.RegisterCreatedObjectUndo(root, "つららを付ける");
            root.transform.SetParent(parent, false);
            root.AddComponent<MeshFilter>().sharedMesh = SaveMesh(meshName, icicles);
            root.AddComponent<MeshRenderer>().sharedMaterial = LoadOrCreateMaterial();
            return root.transform;
        }

        // 頭の骨の向きはモデルごとに違う。まっすぐ立った姿勢を一瞬だけ取らせ、その時に真下へ垂れる向きに合わせる
        private static void AlignToUprightHead(Transform icicles, Transform headBone, GuestHead guest)
        {
            var stand = AssetDatabase.LoadAssetAtPath<AnimationClip>(StandClipPath);
            if (stand == null)
            {
                Debug.LogError("先に「Guestの動きを作る」を実行する");
                return;
            }

            AnimationMode.StartAnimationMode();
            AnimationMode.BeginSampling();
            AnimationMode.SampleAnimationClip(guest.gameObject, stand, 0f);
            AnimationMode.EndSampling();
            Quaternion rotation = Quaternion.Inverse(headBone.rotation) * guest.transform.rotation;
            float scale = guest.transform.lossyScale.x / headBone.lossyScale.x;
            AnimationMode.StopAnimationMode();

            icicles.localRotation = rotation;
            icicles.localScale = Vector3.one * scale;
        }

        private static Mesh SaveMesh(string meshName, Icicle[] icicles)
        {
            var vertices = new List<Vector3>();
            foreach (Icicle icicle in icicles) AddIcicle(vertices, icicle);

            // 面ごとに頂点を分け、氷らしく角ばって見せる
            var triangles = new int[vertices.Count];
            for (int i = 0; i < triangles.Length; i++) triangles[i] = i;

            string path = $"{Folder}{meshName}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            bool isNew = mesh == null;
            if (isNew) mesh = new Mesh();
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            if (isNew) AssetDatabase.CreateAsset(mesh, path);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        private static void AddIcicle(List<Vector3> vertices, Icicle icicle)
        {
            // 途中に少し膨らみを付け、ただの円すいに見えないようにする
            Vector3 middle = icicle.Root + Vector3.down * (icicle.Length * 0.35f);
            Vector3 tip = icicle.Root + Vector3.down * icicle.Length;

            for (int i = 0; i < Sides; i++)
            {
                Vector3 side = Direction(i);
                Vector3 next = Direction(i + 1);
                Vector3 topA = icicle.Root + side * icicle.Radius;
                Vector3 topB = icicle.Root + next * icicle.Radius;
                Vector3 middleA = middle + side * (icicle.Radius * 0.75f);
                Vector3 middleB = middle + next * (icicle.Radius * 0.75f);

                vertices.AddRange(new[] { topA, topB, middleA });
                vertices.AddRange(new[] { topB, middleB, middleA });
                vertices.AddRange(new[] { middleA, middleB, tip });
            }
        }

        private static Vector3 Direction(int index)
        {
            float angle = index * 2f * Mathf.PI / Sides;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        private static Material LoadOrCreateMaterial()
        {
            string path = Folder + "M_GuestIcicle.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            material = new Material(Shader.Find("HeatSeeker/Retro Lit")) { color = new Color(0.62f, 0.75f, 0.85f) };
            material.SetTexture("_EmissiveTex", AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "White.png"));
            material.SetColor("_EmissionColor", new Color(0.03f, 0.05f, 0.09f, 1f));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
