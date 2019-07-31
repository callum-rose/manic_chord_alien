using UnityEngine;

namespace CustomExtensions
{
    public static class Vector2IntExtensions
    {
        public static Vector2Int Add(this Vector2Int left, Vector2Int right)
        {
            return new Vector2Int(left.x + right.x, left.y + right.y);
        }

        public static Vector2Int Subtract(this Vector2Int left, Vector2Int right)
        {
            return new Vector2Int(left.x - right.x, left.y - right.y);
        }

        public static float Distance(this Vector2Int left, Vector2Int right)
        {
            int dx = left.x - right.x;
            int dy = left.y - right.y;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }
    }
}
