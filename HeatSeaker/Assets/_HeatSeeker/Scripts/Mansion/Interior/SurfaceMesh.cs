using System.Collections.Generic;
using UnityEngine;

namespace HeatSeeker.Mansion
{
    /// <summary>1つの素材で塗る面を集めた形。</summary>
    public sealed class SurfaceMesh
    {
        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<Vector2> Uvs { get; } = new List<Vector2>();
        public List<int> Triangles { get; } = new List<int>();

        /// <summary>四角い面を足す。</summary>
        /// <param name="corner">見る側から見て、左下の角</param>
        /// <param name="right">左下から右下まで</param>
        /// <param name="up">左下から左上まで</param>
        /// <param name="picture">絵の中で使う範囲</param>
        public void Add(Vector3 corner, Vector3 right, Vector3 up, Rect picture)
        {
            int first = Vertices.Count;
            Vertices.AddRange(new[] { corner, corner + right, corner + right + up, corner + up });
            Uvs.AddRange(new[]
            {
                new Vector2(picture.xMin, picture.yMin), new Vector2(picture.xMax, picture.yMin),
                new Vector2(picture.xMax, picture.yMax), new Vector2(picture.xMin, picture.yMax),
            });
            Triangles.AddRange(new[] { first, first + 3, first + 2, first, first + 2, first + 1 });
        }
    }
}
