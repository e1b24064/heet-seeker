using System;
using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Ending;
using HeatSeeker.Guest;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace HeatSeeker.Editor
{
    /// <summary>館のGuestを、エンディングへ写す。体と裂けた頭の動きだけを残し、考える仕組みや当たり判定は外す。</summary>
    internal sealed class EndingGuestCopy
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Ending/";
        private const float TrembleDegrees = 3f;

        // 裂けた頭の形。どの場面のGuestも同じ物を使う
        private readonly List<Mesh> _shapes = new List<Mesh>();

        /// <param name="parent">Timelineで動かす親</param>
        /// <param name="eyes">顔を向ける相手</param>
        /// <param name="staysOnGround">足を地面に合わせるか。除雪車に取り付く時や、投げ出される時は合わせない</param>
        /// <returns>写したGuest。館にGuestがいなければnull</returns>
        public EndingGuest Build(Scene scene, Transform parent, Transform eyes, bool staysOnGround)
        {
            Scene mansion = EditorSceneManager.OpenScene(IntroSceneMenu.MansionScene, OpenSceneMode.Additive);
            GuestHead source = mansion.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<GuestHead>(true)).FirstOrDefault();
            SceneManager.SetActiveScene(scene);
            if (source == null) Debug.LogWarning("館のシーンにGuestがいないので、エンディングの最後に出せない");
            EndingGuest guest = source == null ? null : SetUp(Object.Instantiate(source.gameObject, parent), eyes);
            if (guest != null) guest.GetComponent<GuestGrounding>().enabled = staysOnGround;
            // 館のシーンは、保存せずに閉じる
            EditorSceneManager.CloseScene(mansion, true);
            return guest;
        }

        private EndingGuest SetUp(GameObject guest, Transform eyes)
        {
            guest.name = "Body";
            guest.SetActive(true);
            guest.transform.localPosition = Vector3.zero;
            guest.transform.localRotation = Quaternion.identity;
            Strip(guest);

            var animator = guest.GetComponent<Animator>();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (SkinnedMeshRenderer skin in guest.GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.updateWhenOffscreen = true;

            var head = guest.GetComponent<GuestHead>();
            var values = new SerializedObject(head);
            values.FindProperty("_target").objectReferenceValue = eyes;
            values.FindProperty("_trembleDegrees").floatValue = TrembleDegrees;
            var tornHead = (Transform)values.FindProperty("_tornHead").objectReferenceValue;
            values.ApplyModifiedPropertiesWithoutUndo();

            var ending = guest.AddComponent<EndingGuest>();
            UiParts.Assign(ending, "_head", head);
            UiParts.Assign(ending, "_animator", animator);
            UiParts.Assign(ending, "_tornHead", tornHead);
            SnowcatMenu.AssignList(ending, "_shapes", UseShapes(tornHead));
            return ending;
        }

        private List<Object> UseShapes(Transform tornHead)
        {
            MeshFilter[] filters = tornHead.GetComponentsInChildren<MeshFilter>(true);
            for (int i = 0; i < filters.Length; i++)
            {
                if (i == _shapes.Count) _shapes.Add(CopyShape(filters[i].sharedMesh, $"{ArtFolder}GuestTornHead{i}.asset"));
                filters[i].sharedMesh = _shapes[i];
            }
            return filters.Cast<Object>().ToList();
        }

        // 顎を動かすには頂点を書き換えられる形が要るので、モデルの中身を写し取る
        private static Mesh CopyShape(Mesh source, string path)
        {
            var copy = new Mesh { indexFormat = source.indexFormat, vertices = source.vertices, normals = source.normals, uv = source.uv, subMeshCount = source.subMeshCount };
            for (int i = 0; i < source.subMeshCount; i++) copy.SetTriangles(source.GetTriangles(i), i);
            copy.RecalculateBounds();
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(copy, path);
            return copy;
        }

        // ほかの部品に必要とされている物は先に消せないので、必要とされていない物から順に消す
        private static void Strip(GameObject guest)
        {
            while (true)
            {
                Component[] rest = guest.GetComponentsInChildren<Component>(true).Where(part => part != null && !IsKept(part)).ToArray();
                Component[] free = rest.Where(part => !rest.Any(other => other != part && other.gameObject == part.gameObject && Needs(other.GetType(), part.GetType()))).ToArray();
                if (free.Length == 0) return;
                foreach (Component part in free) Object.DestroyImmediate(part);
            }
        }

        private static bool IsKept(Component part) =>
            part is Transform || part is Animator || part is Renderer || part is MeshFilter || part is GuestHead || part is GuestGrounding;

        private static bool Needs(Type owner, Type part) =>
            owner.GetCustomAttributes(typeof(RequireComponent), true).Cast<RequireComponent>()
                .SelectMany(need => new[] { need.m_Type0, need.m_Type1, need.m_Type2 })
                .Any(need => need != null && need.IsAssignableFrom(part));
    }
}
