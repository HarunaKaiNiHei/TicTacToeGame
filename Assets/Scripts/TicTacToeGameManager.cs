using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Collections;


public class TicTacToeGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    [SerializeField] private bool aiPlaysFirst = false;
    [SerializeField] private float aiThinkingDelay = 0.5f;
    
    [Header("References")]
    [SerializeField] private TicTacToeBoardController boardController;
    [SerializeField] private TicTacToeUIController uiController;
    
    private TicTacToeAI ai;
    private Player currentPlayer = Player.X;
    private GameState gameState = GameState.Playing;
    private bool isAITurn = false;
    

    private int gamesPlayed = 0;
    private int xWins = 0;
    private int oWins = 0;
    private int draws = 0;

    public Player CurrentPlayer => currentPlayer;
    public GameState GameState => gameState;
    public bool IsAITurn => isAITurn;

    void Start()
    {
        InitializeGame();
        SubscribeToEvents();
    }

    void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    private void InitializeGame()
    {
        var aiRole = aiPlaysFirst ? Player.X : Player.O;
        ai = new TicTacToeAI(aiRole);
        
        ResetGame();
        
        Debug.Log($"Game initialized - AI plays as: {aiRole}");
    }

    private void SubscribeToEvents()
    {
        //Board event
        if (boardController != null)
        {
            boardController.OnCellClicked += HandleCellClicked;
        }
        
        //UI event
        if (uiController != null)
        {
            uiController.OnRestartGame += HandleRestartGame;
            uiController.OnToggleAI += HandleToggleAI;
        }
        
        //Game event
        GameEvents.OnMoveMade += HandleMoveMade;
        GameEvents.OnGameStateChanged += HandleGameStateChanged;
    }

    private void UnsubscribeFromEvents()
    {
        if (boardController != null)
        {
            boardController.OnCellClicked -= HandleCellClicked;
        }
        
        if (uiController != null)
        {
            uiController.OnRestartGame -= HandleRestartGame;
            uiController.OnToggleAI -= HandleToggleAI;
        }
        
        GameEvents.OnMoveMade -= HandleMoveMade;
        GameEvents.OnGameStateChanged -= HandleGameStateChanged;
    }

    //Cell clicked event
    private void HandleCellClicked(int cellIndex)
    {
        if (gameState != GameState.Playing) return;
        if (isAITurn) return;
        if (currentPlayer == ai.AIPlayer) return;
        
        MakePlayerMove(cellIndex);
    }

    //Player movement
    private void MakePlayerMove(int cellIndex)
    {
        var result = ai.MakeMove(cellIndex, currentPlayer);
        
        if (!result.IsValid)
        {
            Debug.LogWarning($"Invalid move at cell {cellIndex}");
            uiController?.ShowInvalidMoveWarning();
            return;
        }
        
        ProcessMoveResult(result);
        
        //Check if game is over, if not then AI's turn 
        if (gameState == GameState.Playing && currentPlayer == ai.AIPlayer)
        {
            StartAITurn();
        }
    }

    //AI's turn
    private void StartAITurn()
    {
        isAITurn = true;
        uiController?.SetAITurnIndicator(true);
        
        StartCoroutine(AIMoveWithDelay());
    }

    //AI movement
    private IEnumerator AIMoveWithDelay()
    {
        yield return new WaitForSeconds(aiThinkingDelay);
        
        var aiMove = ai.CalculateBestMove();
        var result = ai.MakeMove(aiMove, ai.AIPlayer);
        
        ProcessMoveResult(result);
        
        isAITurn = false;
        uiController?.SetAITurnIndicator(false);
    }

    //Move result
    private void ProcessMoveResult(MoveResult result)
    {
        if (!result.IsValid) return;
        
        //Update board
        boardController?.UpdateCell(result.Position, result.Player);
        
        //Switch current player
        currentPlayer = currentPlayer == Player.X ? Player.O : Player.X;
        gameState = result.NewState;
        
        GameEvents.TriggerMoveMade(result);
        
        //Check if game is over
        if (gameState != GameState.Playing)
        {
            GameEvents.TriggerGameStateChanged(gameState);
            HandleGameEnd(gameState);
        }
        else
        {
            uiController?.UpdateCurrentPlayer(currentPlayer);
        }
    }

    //End of game
    private void HandleGameEnd(GameState state)
    {
        gamesPlayed++;
        
        switch (state)
        {
            case GameState.XWin:
                xWins++;
                break;
            case GameState.OWin:
                oWins++;
                break;
            case GameState.Draw:
                draws++;
                break;
        }
        
        uiController?.ShowGameResult(state, xWins, oWins, draws);
    }


    private void HandleMoveMade(MoveResult result)
    {
        Debug.Log($"Move processed: {result.Player} at {result.Position}");
    }

    private void HandleGameStateChanged(GameState state)
    {
        Debug.Log($"Game state changed to: {state}");
    }

    private void HandleRestartGame()
    {
        ResetGame();
    }

    //AI first
    private void HandleToggleAI(bool aiFirst)
    {
        aiPlaysFirst = aiFirst;
        InitializeGame();
    }


    [ContextMenu("Reset Game")]
    public void ResetGame()
    {
        ai?.Reset();
        currentPlayer = Player.X;
        gameState = GameState.Playing;
        isAITurn = false;
        
        boardController?.ResetBoard();
        uiController?.ResetUI();
        uiController?.UpdateCurrentPlayer(currentPlayer);
        
        if (aiPlaysFirst && ai?.AIPlayer == Player.X)
        {
            StartAITurn();
        }
    }

    
    //Fetch game statistic
    public (int games, int xWins, int oWins, int draws) GetGameStats()
    {
        return (gamesPlayed, xWins, oWins, draws);
    }

    //Prentend AI thinks for few seconds
    public void SetAIThinkingDelay(float delay)
    {
        aiThinkingDelay = Mathf.Max(0, delay);
    }

    //Present board state
    public Player[] GetCurrentBoardState()
    {
        return ai?.Board;
    }

   //Check if it's AI's turn
    public bool IsAIPlayerTurn()
    {
        return currentPlayer == ai?.AIPlayer && gameState == GameState.Playing;
    }
}