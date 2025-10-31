using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//Player tag
public enum Player
{
    None = 0,
    X = 1,
    O = 2
}


//Game State
public enum GameState
{
    Playing,
    XWin,
    OWin,
    Draw
}