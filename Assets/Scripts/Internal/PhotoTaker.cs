#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class PhotoTaker : MonoBehaviour
{
    [SerializeField] int scale = 1;
    [SerializeField] string suffix = "screen_shot";

    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.P))
        //    TakePhoto();

        if (Input.GetKeyDown(KeyCode.S))
            TakeScreenShot();
    }

    public void TakeScreenShot()
    {
        int screenShotNum = PlayerPrefs.GetInt("screen_shot", 0);
        string path = string.Format(
                @"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos\{0}_{1}_{2}x{3}@{4}x.png",
                suffix,
                screenShotNum,
                Screen.width,
                Screen.height,
                scale
            );

        ScreenCapture.CaptureScreenshot(path, scale);

        PlayerPrefs.SetInt("screen_shot", ++screenShotNum);

        Debug.Log("Screenshot saved to path: " + path);
    }

    //private void TakePhoto()
    //{
    //    Camera cam = GetComponent<Camera>();

    //    RenderTexture rt = RenderTexture.GetTemporary(cam.pixelWidth, cam.pixelHeight, 32);
    //    cam.targetTexture = rt;

    //    cam.Render();

    //    Texture2D tex = new Texture2D(rt.width, rt.height);

    //    Rect rectReadPicture = new Rect(0, 0, cam.pixelWidth, cam.pixelHeight);

    //    RenderTexture.active = rt;

    //    // Read pixels
    //    tex.ReadPixels(rectReadPicture, 0, 0);
    //    tex.Apply();

    //    RenderTexture.active = null;
    //    cam.targetTexture = null;
    //    rt.Release();

    //    if (!Directory.Exists(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos"))
    //        Directory.CreateDirectory(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos");

    //    File.WriteAllBytes(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos\afe.png", tex.EncodeToPNG());
    //}
}
#endif