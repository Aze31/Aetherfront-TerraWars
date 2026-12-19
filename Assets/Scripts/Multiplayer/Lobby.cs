using UnityEngine;
using TMPro;

public class Lobby : MonoBehaviour
{
    //dont forget to add the UI elements into this
    public TMP_Text lobbyCodeText;
    public TMP_Text lobbyList;
    public TMP_InputField joinCodeInput;

    public void CreateLobby()
    {
        StartCoroutine(
            BaseManager.Instance.CallRPC(
                "create_lobby",
                "{}",
                OnLobbyCreated,
                OnLobbyError
            )
        );
    }


    private void OnLobbyCreated(string response)
    {
        string code = response.Trim('"');

        lobbyCodeText.text = code;

        Debug.Log("Lobby was made with the code: " + code);
    }

    public void JoinLobby()
    {
        string code = joinCodeInput.text
            .Trim()
            .ToUpperInvariant();

        string json = JsonUtility.ToJson(
            new JoinLobbyRequest { input_code = code }
        );

        StartCoroutine(
            BaseManager.Instance.CallRPC(
                "join_lobby",
                json,
                OnLobbyJoined,
                OnLobbyError
            )
        );
    }

    private void OnLobbyJoined(string response)
    {
        Debug.Log("Joined lobby: " + response);

        // Next: enter the multiplayer match.
    }

    private void OnLobbyError(string error)
    {
        Debug.LogError("Lobby error: " + error);
    }

    [System.Serializable]
    private class JoinLobbyRequest
    {
        public string input_code;
    }
}