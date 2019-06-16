using UnityEditor;
using UnityEngine;
using Utils;
using System.Text;

public class CompressionHelperWindow : EditorWindow
{
    private static CompressionHelperWindow window;

    string decompressedText;
    string compressedText;

    Vector2 decompressionTextScrollPos;
    Vector2 compressionTextScrollPos;

    [MenuItem("Window/Compression Helper")]
    public static void ShowWindow()
    {
        window = GetWindow(typeof(CompressionHelperWindow)) as CompressionHelperWindow;
        window.position = new Rect(400, 100, 800, 700);
    }

    private void OnGUI()
    {
        GUILayout.BeginVertical();

        // decompressed bit

        GUILayout.Label("Decompressed Text", EditorStyles.boldLabel);

        decompressionTextScrollPos = GUILayout.BeginScrollView(decompressionTextScrollPos, GUILayout.MaxHeight(300));
        decompressedText = GUILayout.TextArea(decompressedText, GUILayout.ExpandHeight(true));
        GUILayout.EndScrollView();

        // action buttons

        GUILayout.Label("Actions", EditorStyles.boldLabel);

        GUILayout.BeginHorizontal();

        if (GUILayout.Button("Compress") && decompressedText != null)
            compressedText = ZipUtil.CompressToString(decompressedText);
        if (GUILayout.Button("Decompress") && compressedText != null)
            decompressedText = ZipUtil.Decompress(compressedText);
        if (GUILayout.Button("Prettify") && decompressedText != null)
            decompressedText = Prettify(decompressedText);
        if (GUILayout.Button("Deprettify") && decompressedText != null)
            decompressedText = Deprettify(decompressedText);

        GUILayout.EndHorizontal();

        // compresed bit

        GUILayout.Label("Compressed Text", EditorStyles.boldLabel);

        compressionTextScrollPos = GUILayout.BeginScrollView(compressionTextScrollPos, GUILayout.MaxHeight(300));
        compressedText = GUILayout.TextArea(compressedText, GUILayout.ExpandHeight(true));
        GUILayout.EndScrollView();

        GUILayout.EndVertical();
    }

    private string Deprettify(string json)
    {
        string[] splitJson = json.Split('\n', '\t');
        StringBuilder reconstructedStringBuilder = new StringBuilder();
        for (int i = 0; i < splitJson.Length; i++)
            reconstructedStringBuilder.Append(splitJson[i]);
        return reconstructedStringBuilder.ToString();
    }

    private string Prettify(string json)
    {
        int unmatchedLeftBraceCount = 0;

        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < json.Length; i++)
        {
            char c = json[i];

            sb.Append(c);

            switch (c)
            {
                case '{':
                case '[':
                    sb.Append('\n');
                    unmatchedLeftBraceCount++;

                    for (int b = 0; b < unmatchedLeftBraceCount; b++)
                        sb.Append('\t');
                    break;

                case '}':
                case ']':
                    sb.Append('\n');
                    for (int b = 0; b < unmatchedLeftBraceCount; b++)
                        sb.Append('\t');
                    unmatchedLeftBraceCount--;
                    break;

                case ',':
                    sb.Append('\n');
                    for (int b = 0; b < unmatchedLeftBraceCount; b++)
                        sb.Append('\t');
                    break;
            }
        }

        return sb.ToString();
    }
}
