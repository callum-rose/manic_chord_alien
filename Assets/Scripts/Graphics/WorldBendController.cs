using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldBendController : Singleton<WorldBendController> 
{
    [SerializeField] Camera camera;
    [SerializeField, Range(-0.01f, 0)] float bendAmount;
    [SerializeField] float camZOffset;
    [SerializeField] float cullingBoundsScaleFactor = 1;

    public void SetBend(float bendAmount)
    {
        this.bendAmount = bendAmount;

        Shader.SetGlobalFloat("WorldBendAmount", bendAmount);
    }

    public void SetOffset (float offset)
    {
        Shader.SetGlobalFloat("WorldBendCamZOffset", offset);
    }

    private void OnValidate()
    {
        SetBend(bendAmount);
        SetOffset(camZOffset);
    }

    private void OnPreCull()
    {
        if (Mathf.Abs(cullingBoundsScaleFactor) < Mathf.Epsilon)
            // return if 0 because of matrix error stuff
            return;

        // enlarge the projection matrix to stop things slightly outside the view frustrum being culled
        camera.projectionMatrix = Matrix4x4.Perspective(
            camera.fieldOfView * cullingBoundsScaleFactor, 
            camera.aspect, 
            camera.nearClipPlane, 
            camera.farClipPlane
        );
    }

    private void OnPreRender()
    {
        camera.ResetProjectionMatrix();
    }
}
