using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class BaseManager : MonoBehaviour
{
    public static BaseManager Instance;

    [Header("Supabase Settings")]
    public string projectUrl = "https://dwmzlqhblfpmhxigajkg.supabase.com";
    public string publishableKey = "sb_publishable_ZeTVBRzGrOj6x047pgAoUA_Nd89QTlU";
    private string accessToken; // how do i find the access token from the base

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetAccessToken(string token)
    {
        accessToken = token;
    }

    public IEnumerator CallRPC(
        string functionName,
        string jsonBody,
        Action<string> onSuccess,
        Action<string> onError)
    {
        string url =
            projectUrl.TrimEnd('/') +
            "/rest/v1/rpc/" +
            functionName;

        byte[] body =
            Encoding.UTF8.GetBytes(jsonBody);

        using (UnityWebRequest request =
            new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler =
                new UploadHandlerRaw(body);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            request.SetRequestHeader(
                "apikey",
                publishableKey
            );

            request.SetRequestHeader(
                "Authorization",
                "Bearer " + accessToken
            );

            yield return request.SendWebRequest();

            if (request.result ==
                UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke(
                    request.downloadHandler.text
                );
            }
            else
            {
                onError?.Invoke(
                    request.downloadHandler.text
                );
            }
        }
    }
}