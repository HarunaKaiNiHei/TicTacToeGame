using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.Collections;

public class TicTacToeBoardController : MonoBehaviour
{
   [Header("Board Settings")]
   [SerializeField] private TicTacToeCell[] cells = new TicTacToeCell[9];
    
    //Click event
    public event Action<int> OnCellClicked;

    void Start()
    {
        InitializeCells();
    }

   //Initialization
    private void InitializeCells()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] != null)
            {
                int cellIndex = i; 
                cells[i].Initialize(cellIndex, OnCellClick);
            }
        }
    }

    //Handle the click event
    private void OnCellClick(int cellIndex)
    {
        OnCellClicked?.Invoke(cellIndex);
    }

    //Update UI
    public void UpdateCell(int position, Player player)
    {
        if (position < 0 || position >= cells.Length) return;
        if (cells[position] == null) return;
        
        cells[position].SetPlayer(player);
    }

    //Reset the board
    public void ResetBoard()
    {
        foreach (var cell in cells)
        {
            if (cell != null)
            {
                cell.ResetCell();
            }
        }
    }

    //Make sure the cells are interactable
    public void SetCellsInteractable(bool interactable)
    {
        foreach (var cell in cells)
        {
            if (cell != null)
            {
                cell.SetInteractable(interactable);
            }
        }
    }
}
