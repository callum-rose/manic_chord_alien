using UnityEngine.Networking;
using UnityEngine;

public static class EmailManager
{
    private static string m_defaultEmail = "callumrose1995@gmail.com";

    public static void OpenDefaultApp(string subject, string body)
    {
        Send(m_defaultEmail, subject, body);
    }

    public static void Send(string to, string subject, string body)
    {
        Application.OpenURL(
            string.Format(
                "mailto:{0}?subject={1}&body={2}",
                to,
                EscapeUrl(subject),
                EscapeUrl(body)
            )
        );
    }

    private static string EscapeUrl(string url)
    {
        return UnityWebRequest.EscapeURL(url).Replace("+", "%20");
    }
}
