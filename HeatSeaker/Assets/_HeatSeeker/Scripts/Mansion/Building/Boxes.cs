using UnityEngine;

namespace HeatSeeker.Mansion
{
    internal static class Boxes
    {
        /// <summary>当たり判定のある箱。</summary>
        /// <param name="min">左、下、手前の角（m）</param>
        /// <param name="max">右、上、奥の角（m）</param>
        public static GameObject Create(Transform parent, string name, Material material, Vector3 min, Vector3 max)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(parent, false);
            box.transform.localPosition = (min + max) * 0.5f;
            box.transform.localScale = max - min;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            return box;
        }
    }
}
