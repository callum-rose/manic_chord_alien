using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class AlienViewCamManager : MonoBehaviour
{
    [SerializeField] CinemachineDollyCart dollyCart;
    [SerializeField] CinemachineMixingCamera mixCam;

    private readonly float touchRotateFactor = 360f / Screen.width;
    private readonly float touchZoomFactor = 2f / Screen.height;

    private void Start()
    {
        mixCam.SetWeight(0, 1);
        mixCam.SetWeight(1, 0);

        StartCoroutine(CheckTouchMovedRoutine());
    }

    private IEnumerator CheckTouchMovedRoutine()
    {
        // wait for dolly cart to reach the end
        while (dollyCart.m_Position < dollyCart.m_Path.PathLength - 0.2f)
            yield return null;

        CinemachineVirtualCameraBase dollyCam = mixCam.ChildCameras[0];
        CinemachineFreeLook freeCam = mixCam.ChildCameras[1].GetComponent<CinemachineFreeLook>();

        freeCam.enabled = false;

        while (true)
        {
            // wait for input
            while (Input.touchCount == 0)
                yield return null;

            // has input, move to free look cam
            freeCam.enabled = true;
            // set free view cam to normal cam pos
            freeCam.transform.position = dollyCam.transform.position;
            freeCam.transform.rotation = dollyCam.transform.rotation;

            yield return StartCoroutine(MixCams(0, 1));

            // wait for no input
            while (Input.touchCount > 0)
            {
                freeCam.m_Heading.m_Bias += Input.touches[0].deltaPosition.x * touchRotateFactor;
                freeCam.m_YAxis.Value += Input.touches[0].deltaPosition.y * touchZoomFactor;

                yield return null;
            }

            // has no input, move to normal cam
            yield return StartCoroutine(MixCams(1, 0));

            freeCam.enabled = false;

            // restart
        }
    }

    private IEnumerator MixCams(int fromIndex, int toIndex)
    {
        const float duration = 1;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float m = t / duration;
            mixCam.SetWeight(fromIndex, 1f - m);
            mixCam.SetWeight(toIndex, m);

            yield return null;
        }
    }

    private bool IsMouseInScreen()
    {
        Rect screenRect = new Rect(0, 0, Screen.width, Screen.height);
        return screenRect.Contains(Input.mousePosition);
    }
}
