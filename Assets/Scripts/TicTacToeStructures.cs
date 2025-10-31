using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Collections;


public struct MoveResult
{
    public bool IsValid;
    public GameState NewState;
    public int Position;
    public Player Player;
    
    public static MoveResult Invalid => new MoveResult { IsValid = false };
    public static MoveResult CreateValid(int position, Player player, GameState state) => 
        new MoveResult { IsValid = true, Position = position, Player = player, NewState = state };
}


public static class GameEvents
{
    public static event Action<MoveResult> OnMoveMade;
    public static void TriggerMoveMade(MoveResult result) => OnMoveMade?.Invoke(result);
    
    public static event Action<GameState> OnGameStateChanged;
    public static void TriggerGameStateChanged(GameState state) => OnGameStateChanged?.Invoke(state);
    
    public static event Action<int, long> OnAIMoveCalculated;
    public static void TriggerAIMoveCalculated(int move, long calculationTime) => OnAIMoveCalculated?.Invoke(move, calculationTime);
}