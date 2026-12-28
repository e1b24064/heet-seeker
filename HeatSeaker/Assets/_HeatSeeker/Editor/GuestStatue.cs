using System.Collections.Generic;
using System.Linq;
using HeatSeeker.Guest;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatSeeker.Editor
{
    /// <summary>館のGuestの、立った姿を写し取った、動かない形を作る。考える仕組みも音も付かない。</summary>
    internal static class GuestStatue
    {
        private const string ArtFolder = "Assets/_HeatSeeker/Art/Ending/";
        private const string StandPath = "Assets/_HeatSeeker/Art/Guest/Animations/Stand.anim";

        /// <returns>足元が原点で、前を向いた形。Guestがいなければnull</returns>
        public static GameObject Build(Scene scene)
        {
            Scene mansion = EditorSceneManager.OpenScene(IntroSceneMenu.MansionScene, OpenSceneMode.Additive);
            GuestHead head = mansion.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<GuestHead>(true)).FirstOrDefault();
            GameObject statue = null;
            if (head == null) Debug.LogWarning("館のシーンにGuestがいないので、エンディングの最後に立たせられない");
            else statue = Copy(head.gameObject, scene);
            // 館のシーンは、保存せずに閉じる
            EditorSceneManager.CloseScene(mansion, true);
            SceneManager.SetActiveScene(scene);
            return statue;
        }

        private static GameObject Copy(GameObject guest, Scene scene)
        {
            guest.SetActive(true);
            var stand = AssetDatabase.LoadAssetAtPath<AnimationClip>(StandPath);
            var animator = guest.GetComponentInChildren<Animator>(true);
            AnimationMode.StartAnimationMode();
            if (stand != null && animator != null)
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(animator.gameObject, stand, 0f);
                AnimationMode.EndSampling();
            }

            SceneManager.SetActiveScene(scene);
            var statue = new GameObject("Guest");
            Matrix4x4 toGuest = Matrix4x4.TRS(guest.transform.position, guest.transform.rotation, Vector3.one).inverse;
            var parts = new List<Transform>();
            float lowest = float.MaxValue;
            foreach (Renderer part in guest.GetComponentsInChildren<Renderer>())
            {
                Mesh mesh = Bake(part, toGuest, $"{ArtFolder}Guest{parts.Count}.asset");
                if (mesh == null) continue;

                var copy = new GameObject(part.name);
                copy.transform.SetParent(statue.transform, false);
                copy.AddComponent<MeshFilter>().sharedMesh = mesh;
                copy.AddComponent<MeshRenderer>().sharedMaterials = part.sharedMaterials;
                parts.Add(copy.transform);
                lowest = Mathf.Min(lowest, mesh.bounds.min.y);
            }
            foreach (Transform part in parts) part.localPosition = new Vector3(0f, -lowest, 0f);
            AnimationMode.StopAnimationMode();
            return statue;
        }

        private static Mesh Bake(Renderer part, Matrix4x4 toGuest, string path)
        {
            if (!part.enabled) return null;

            var source = new Mesh();
            if (part is SkinnedMeshRenderer skin) skin.BakeMesh(source, true);
            else if (part is MeshRenderer && part.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null) source = Object.Instantiate(filter.sharedMesh);
            else return null;

            Matrix4x4 place = toGuest * part.transform.localToWorldMatrix;
            source.vertices = source.vertices.Select(point => place.MultiplyPoint3x4(point)).ToArray();
            source.normals = source.normals.Select(normal => place.MultiplyVector(normal).normalized).ToArray();
            source.RecalculateBounds();
            // 隠している物は、大きさを0にしてあることがある
            if (source.bounds.size.magnitude < 0.01f) return null;

            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(source, path);
            return source;
        }
    }
}
