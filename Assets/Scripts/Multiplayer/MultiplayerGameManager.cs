using System.Collections.Generic;
using UnityEngine;

public class MultiplayerGameManager : MonoBehaviour
{
    //the purpose of this class is to process inputs within the multiplayer Scene (separate scene) and send the requests to the server for forwarding to the other player's UI
    //it may be reasonable to have one class for sending requests and another class for processing requests and tracking game actions on the 
    // board that the players actually end up playing on. So this script runs a request up to the BaseManager, which sends it to the supabase
    //place that I have open, which then gets recorded by both clients' board state update class which fixes thei visuals to be in sync.
    //then i have to figure out the meta...

    //but all game actions and the board state are tracked/handled here.
    //since its ambiguous which side is which, I will have to decide a player 1 and a player 2 in this class so each player builds on the same side and the corrdinate systems work out.
    //the player 1 should have the right view, where 1,1 is their left bottom corner, and for player 2 flip the board about x, so their bottom right is 1,5
    //dangit
    private const int BoardSize = 5;
    public static Tile[,] battleField_MP = new Tile[BoardSize + 1, BoardSize + 1]; // the most important object of them all
    private readonly TilePrefab[,] tileViews_MP = new TilePrefab[BoardSize + 1, BoardSize + 1];
    public int Player1Health;
    public List<Card> player1Deck;
    public List<Card> player2Deck;

    public int Player2Health;
    public void initBattlefield()
    {
        battleField_MP = new Tile[BoardSize + 1, BoardSize + 1];
        Player1Health = 30;
        Player2Health = 30;
        //hopefully reset the board
        //TODO: check which players cient this script is
        player1Deck = MP_UIManager.getInstance().thisPlayerDeck;
        
    }
    public void placeUnit(int x, int y, Unit unit) 
    //idk if the server should validate a move and push it here or if this script should validate the move then tell the server if its legal
    {
        if (battleField_MP[x, y].canCross(unit.ability))
        {
            
        }
    }
    public void moveUnitTo(int x, int y, Unit unit)
    {
        //before running this, check that the unit is able to move
        //remember that units only get to move once per turn
        //i will add a signal for the server here later once formatting is done and the server scripts are finished.
    }
    public void resolveTactic(Tactic tactic)
    {
        
    }
    public void placeTerrain(int x, int y, Terrain terrain)
    {
        //first check that either the tile is not occupied, or the terrain of choice can overlay the tile that's there.
        //then check to make sure that the tile can be legally placed here. This means the tile is either in your home row, or 
        //
    }


}