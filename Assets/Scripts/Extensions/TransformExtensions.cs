using UnityEngine;
using System.Collections.Generic;

namespace CustomExtensions
{
    public static class TransformExtensions
    {

        public static void SetGlobalScale(this Transform transform, Vector3 globalScale)
        {
            transform.localScale = Vector3.one;
            transform.localScale = new Vector3(
                globalScale.x / transform.lossyScale.x,
                globalScale.y / transform.lossyScale.y,
                globalScale.z / transform.lossyScale.z
            );
        }

        public static void DestroyAllChildren(this Transform transform)
        {
            // remove all existing children
            List<Transform> toDestroy = new List<Transform>();
            foreach (Transform child in transform)
                toDestroy.Add(child);
            toDestroy.ForEach(t => Object.Destroy(t.gameObject));
        }
    }
}