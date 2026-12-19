using UnityEngine;


public class MP_Manager : MonoBehaviour
{
    private const string DefeatedOpponentsKey = "DefeatedOpponents";
    private const int MultiplayerUnlockMask = (1 << 0) | (1 << 1);

    private static MP_Manager instance;

    public static MP_Manager GetInstance()
    {
        if (instance == null)
        {
            instance = FindAnyObjectByType<MP_Manager>();
        }

        if (instance == null)
        {
            instance = new GameObject("MP_Manager").AddComponent<MP_Manager>();
        }

        return instance;
    }

    public bool MultiplayerUnlocked => (PlayerPrefs.GetInt(DefeatedOpponentsKey, 0) & MultiplayerUnlockMask) == MultiplayerUnlockMask;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool PlayerDefeatedOpponent(int opponentNumber)
    {
        if (opponentNumber < 1 || opponentNumber > 2)
        {
            return false;
        }

        int defeatedOpponents = PlayerPrefs.GetInt(DefeatedOpponentsKey, 0);
        return (defeatedOpponents & (1 << (opponentNumber - 1))) != 0;
    }

    public void RecordOpponentDefeat(int opponentNumber)
    {
        if (opponentNumber < 1 || opponentNumber > 2)
        {
            Debug.LogWarning("Cannot record defeat for invalid opponent number " + opponentNumber + ".", this);
            return;
        }

        int defeatedOpponents = PlayerPrefs.GetInt(DefeatedOpponentsKey, 0);
        defeatedOpponents |= 1 << (opponentNumber - 1);
        PlayerPrefs.SetInt(DefeatedOpponentsKey, defeatedOpponents);
        PlayerPrefs.Save();

        if (MultiplayerUnlocked)
        {
            Debug.Log("Both opponents defeated. Multiplayer is now unlocked.");
        }
    }
}