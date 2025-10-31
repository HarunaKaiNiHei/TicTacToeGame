using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Collections;


[System.Serializable]
public class TicTacToeAI
{
    [SerializeField] private Player[] board = new Player[9];
    [SerializeField] private Player aiPlayer;
    [SerializeField] private int moveCount;
    
    //All winning combinations
    private static readonly int[][] WinningCombinations = 
    {
        new[] {0, 1, 2}, // First row
        new[] {3, 4, 5}, // Second row
        new[] {6, 7, 8}, // Third row
        new[] {0, 3, 6}, // First column
        new[] {1, 4, 7}, // Second column
        new[] {2, 5, 8}, // Third column
        new[] {0, 4, 8}, // Diagonal 1
        new[] {2, 4, 6}  // Diagonal 2
    };

    //Corner positions
    private static readonly int[] CornerPositions = { 0, 2, 6, 8 };

    //Edge positions
    private static readonly int[] EdgePositions = { 1, 3, 5, 7 };

    public Player AIPlayer => aiPlayer;
    public int MoveCount => moveCount;
    public Player[] Board => board;

    public TicTacToeAI(Player aiRole)
    {
        aiPlayer = aiRole;
        Reset();
    }

    //Restart
    public void Reset()
    {
        for (int i = 0; i < board.Length; i++)
        {
            board[i] = Player.None;
        }
        moveCount = 0;
        Debug.Log("[TicTacToeAI] Game board reset");
    }

    //AI movement
    public MoveResult MakeMove(int position, Player player)
    {
        
        if (!IsValidMove(position, player))
    {
        Debug.LogWarning($"[TicTacToeAI] Invalid move attempted: Player {player} at position {position}. " +
                        $"Board state: [{string.Join(",", board)}], GameState: {GetGameState()}");
        return MoveResult.Invalid;
    }

        board[position] = player;
        moveCount++;
        
        var gameState = CalculateGameState();
        var result = MoveResult.CreateValid(position, player, gameState);
        
        //Debug.Log($"[TicTacToeAI] Move made: Player {player} at position {position}, GameState: {gameState}");
        
        return result;
    }

    //Best movement decision
    public int CalculateBestMove()
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        int bestMove = aiPlayer == Player.X ? CalculateFirstPlayerMove() : CalculateSecondPlayerMove();
        
        stopwatch.Stop();
        
        //Debug.Log($"[TicTacToeAI] AI calculated move: {bestMove} for player {aiPlayer} in {stopwatch.ElapsedMilliseconds}ms");
        
        return bestMove;
    }

    //Present state
    public GameState GetGameState()
    {
        return CalculateGameState();
    }

    #region Private Methods

    private int CalculateFirstPlayerMove()
    {
        //Debug.Log($"=== AI First Player Move Calculation ===");
        //Debug.Log($"Current board: {string.Join(",", board.Select(p => p == Player.None ? "_" : p.ToString()))}");

        //1. Check winning chance
        var winningMove = FindWinningMove(Player.X);
        //Debug.Log($"Winning move: {winningMove}");
        if (winningMove != -1) return winningMove;

        //2. Defend possible threat
        var blockingMove = FindWinningMove(Player.O);
        //Debug.Log($"Blocking move: {blockingMove}");
        if (blockingMove != -1) return blockingMove;

        //3. Create double threats
        var forkMove = FindForkMove(Player.X);
        //Debug.Log($"Fork move: {forkMove}");
        if (forkMove != -1) return forkMove;

        //4. Occupy the center position
        if (board[4] == Player.None)
        {
            //Debug.Log($"Taking center: 4");
            return 4;
        }
        //Debug.Log($"Center (4) is occupied");

        //5. Occupy the corner position
        var corner = FindEmptyPosition(CornerPositions);
        //Debug.Log($"Corner move: {corner}");
        if (corner != -1) return corner;

        //6. Occupy the edge position
        var edgeMove = FindEmptyPosition(EdgePositions);
        //Debug.Log($"Edge move: {edgeMove}");
        if (edgeMove != -1) return edgeMove;

        //7. Pick the first empty postion when the previous methods didn't work
        for (int i = 0; i < 9; i++)
        {
            if (board[i] == Player.None)
            {
                //Debug.Log($"Fallback: choosing first empty position {i}");
                return i;
            }
        }
    
        //8. Error
        Debug.LogError("AI cannot find any empty position!");
        return -1;
    }

    private int CalculateSecondPlayerMove()
    {
       
        var winningMove = FindWinningMove(Player.O);
        if (winningMove != -1) return winningMove;

       
        var blockingMove = FindWinningMove(Player.X);
        if (blockingMove != -1) return blockingMove;

        //Counter strategy as second player
        if (moveCount == 1)
        {
            if (board[4] == Player.X)
                return FindEmptyPosition(CornerPositions);
            
            if (IsPositionOccupiedBy(CornerPositions, Player.X))
                return 4;
            
            if (IsPositionOccupiedBy(EdgePositions, Player.X))
                return 4;
        }

        
        var forkMove = FindForkMove(Player.O);
        if (forkMove != -1) return forkMove;

       
        if (board[4] == Player.None) return 4;

        
        var corner = FindEmptyPosition(CornerPositions);
        if (corner != -1) return corner;


        return FindEmptyPosition(EdgePositions);


    }

    private int FindWinningMove(Player player)
    {
        foreach (var combo in WinningCombinations)
        {
            int emptyCount = 0;
            int playerCount = 0;
            int emptyPosition = -1;

            foreach (int position in combo)
            {
                if (board[position] == Player.None)
                {
                    emptyCount++;
                    emptyPosition = position;
                }
                else if (board[position] == player)
                {
                    playerCount++;
                }
            }

            if (playerCount == 2 && emptyCount == 1)
                return emptyPosition;
        }
        return -1;
    }

    private int FindForkMove(Player player)
    {
        for (int i = 0; i < 9; i++)
        {
            if (board[i] == Player.None)
            {
                board[i] = player;
                int threatCount = CountWinningOpportunities(player);
                board[i] = Player.None;
                
                if (threatCount >= 2)
                    return i;
            }
        }
        return -1;
    }

    private int CountWinningOpportunities(Player player)
    {
        int count = 0;
        foreach (var combo in WinningCombinations)
        {
            int emptyCount = 0;
            int playerCount = 0;

            foreach (int position in combo)
            {
                if (board[position] == Player.None)
                    emptyCount++;
                else if (board[position] == player)
                    playerCount++;
            }

            if (playerCount == 2 && emptyCount == 1)
                count++;
        }
        return count;
    }

    private int FindEmptyPosition(IEnumerable<int> positions)
    {
       foreach (int position in positions)
        {
            if (board[position] == Player.None)
            {
                //Debug.Log($"Found empty position {position} in position set: {string.Join(",", positions)}");
                return position;
            }
            else
            {
                //Debug.Log($"Position {position} is occupied by {board[position]}");
            }
        }
        return -1;
    }

    private bool IsPositionOccupiedBy(IEnumerable<int> positions, Player player)
    {
        return positions.Any(position => board[position] == player);
    }

    private bool IsValidMove(int position, Player player)
    {
        if (position < 0 || position >= board.Length)
            return false;
            
        if (board[position] != Player.None)
            return false;
            
        if (GetGameState() != GameState.Playing)
            return false;
            
        return true;
    }

    private GameState CalculateGameState()
    {
        foreach (var combo in WinningCombinations)
        {
            if (board[combo[0]] != Player.None && 
                board[combo[0]] == board[combo[1]] && 
                board[combo[1]] == board[combo[2]])
            {
                return board[combo[0]] == Player.X ? GameState.XWin : GameState.OWin;
            }
        }

        if (board.All(cell => cell != Player.None))
            return GameState.Draw;

        return GameState.Playing;
    }

    #endregion
}
