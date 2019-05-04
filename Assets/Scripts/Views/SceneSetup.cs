using UnityEngine;
using System.Collections;

/// Should only be one of these per scene
public abstract class SceneSetup : MonoBehaviour
{
    public abstract void Init(ViewPassThroughData data);
}
