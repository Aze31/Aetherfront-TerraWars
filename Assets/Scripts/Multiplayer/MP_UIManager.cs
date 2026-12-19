using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class MP_UIManager : MonoBehaviour 
{
    //make another battlefield canvas and re-create the field of tileprefabs on it
    //also I can simply replicate the DeckUIManager and CollectionManager features while working, 
    // and probably its smart to find a way to disable them during a battle gamestate
    //this should handle server situations and update the viewed battlefield

    //ok, this class should take inputs from both players cients' and, after being told by the server who is player 1 and who is player 2, 
    //invert the y coordinate of all of player 2's choices. (meaning change 1,1 to 1,5 or 2,2 to 2,4 and vice versa) the virtual board
    //that is stored in the multiplayergamemanager is going to be from player 1's perspective, where 1,1 in the battlefield object matches 1,1 on the board.
    
    private static MP_UIManager instance;

    public static MP_UIManager getInstance()
    {
        if (instance == null)
        {
            instance = FindAnyObjectByType<MP_UIManager>();
        }

        if (instance == null)
        {
            instance = new GameObject("MP_UIManager").AddComponent<MP_UIManager>();
        }

        return instance;
    }

    [Header("Canvases")]
    [SerializeField] private GameObject battleCanvas;
    [SerializeField] private GameObject playerHandPanel;
    [SerializeField] private GameObject deckBuildCanvas;
    [SerializeField] private GameObject lobbyCanvas;

    [Header("Battle UI")]
    [SerializeField] Button passturn;
    [SerializeField] Button nextPhase;
    [SerializeField] Button resign;//oh no
    [SerializeField] TextMeshProUGUI myHealthText;
    [SerializeField] TextMeshProUGUI opponentHealthText;



    [Header("DeckBuild UI")]
    [SerializeField] InputField nameFilter;
    [SerializeField] InputField  copies;
    [SerializeField] Button add;
    [SerializeField] Button remove;



    [Header("lobbyUI")]
    [SerializeField] TextMeshProUGUI lobbyListText;
    [SerializeField] Button makeLobby;
    [SerializeField] Button leaveLobby;

    public List<Card> thisPlayerDeck = new List<Card>();


    public void initBattleifeld()
    {
        battleCanvas.SetActive(true);
    }
    void Start()
    {
        
    }
    void Update()
    {
        if(Keyboard.current.cKey.IsPressed() && !battleCanvas.activeSelf)
        {
            deckBuildCanvas.SetActive(true);
        }
        if (Keyboard.current.spaceKey.IsPressed())
        {
            deckBuildCanvas.SetActive(false);
        }
    }

}