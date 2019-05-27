#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

[RequireComponent(typeof(Camera))]
public class PhotoTaker : MonoBehaviour
{
    [SerializeField] int scale = 1;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
            TakePhoto();

        if (Input.GetKeyDown(KeyCode.S))
            TakeScreenShot();
    }

    private void TakeScreenShot()
    {
        ScreenCapture.CaptureScreenshot(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos", scale);
    }

    private void TakePhoto()
    {
        Camera cam = GetComponent<Camera>();

        RenderTexture rt = RenderTexture.GetTemporary(cam.pixelWidth, cam.pixelHeight, 32);
        cam.targetTexture = rt;

        cam.Render();

        Texture2D tex = new Texture2D(rt.width, rt.height);

        Rect rectReadPicture = new Rect(0, 0, cam.pixelWidth, cam.pixelHeight);

        RenderTexture.active = rt;

        // Read pixels
        tex.ReadPixels(rectReadPicture, 0, 0);
        tex.Apply();

        RenderTexture.active = null;
        cam.targetTexture = null;
        rt.Release();

        if (!Directory.Exists(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos"))
            Directory.CreateDirectory(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos");

        File.WriteAllBytes(@"C:\Users\callu\Documents\GitHub\manic_chord_alien\Photos\afe.png", tex.EncodeToPNG());
    }
}
#endif