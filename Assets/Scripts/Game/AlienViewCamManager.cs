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
        CinemachineVirtualCameraBase dollyCam = mixCam.ChildCameras[0];
        CinemachineFreeLook freeCam = mixCam.ChildCameras[1].GetComponent<CinemachineFreeLook>();

        freeCam.gameObject.SetActive(false);

        // wait for dolly cart to reach the end
        while (dollyCart.m_Position < dollyCart.m_Path.PathLength - 0.2f)
            yield return null;

        freeCam.gameObject.SetActive(true);

        // mix from dolly to free
        yield return StartCoroutine(MixCams(0, 1));

        dollyCam.gameObject.SetActive(false);

        while (true)
        {
            // pan free cam
            bool touchesExist = Input.touchCount > 0;
            freeCam.m_RecenterToTargetHeading.m_enabled = !touchesExist;

            if (touchesExist)
            {
                freeCam.m_XAxis.m_InputAxisValue = Input.touches[0].deltaPosition.x * 0.05f;
                freeCam.m_YAxis.m_InputAxisValue = Input.touches[0].deltaPosition.y * 0.05f;

                freeCam.m_XAxis.m_Recentering.m_enabled = false;
                freeCam.m_YAxisRecentering.m_enabled = false;
            }
            else
            {
                freeCam.m_XAxis.m_InputAxisValue = 0;
                freeCam.m_YAxis.m_InputAxisValue = 0;

                // check need to recenter
                freeCam.m_XAxis.m_Recentering.m_enabled = true;
                freeCam.m_YAxisRecentering.m_enabled = true;
            }

            yield return null;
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

        mixCam.SetWeight(fromIndex, 0);
        mixCam.SetWeight(toIndex, 1);
    }

    private bool IsMouseInScreen()
    {
        Rect screenRect = new Rect(0, 0, Screen.width, Screen.height);
        return screenRect.Contains(Input.mousePosition);
    }
}
