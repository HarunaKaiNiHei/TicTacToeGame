using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class TicTacToeUIController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI currentPlayerText;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private GameObject aiTurnIndicator;
    [SerializeField] private Button restartButton;
    [SerializeField] private Toggle aiFirstToggle;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    
    [Header("Settings")]
    [SerializeField] private string xPlayerName = "X";
    [SerializeField] private string oPlayerName = "O";
    
    public event Action OnRestartGame;
    public event Action<bool> OnToggleAI;

    void Start()
    {
        InitializeUI();
    }

    void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    private void InitializeUI()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(HandleRestartClick);
        }
        
        if (aiFirstToggle != null)
        {
            aiFirstToggle.onValueChanged.AddListener(HandleAIFirstToggle);
        }
        
        ResetUI();
    }

    private void UnsubscribeFromEvents()
    {
        if (restartButton != null)
        {
            restartButton.onClick.RemoveListener(HandleRestartClick);
        }
        
        if (aiFirstToggle != null)
        {
            aiFirstToggle.onValueChanged.RemoveListener(HandleAIFirstToggle);
        }
    }

    //Current player
    public void UpdateCurrentPlayer(Player player)
    {
        if (currentPlayerText != null)
        {
            string playerName = player == Player.X ? xPlayerName : oPlayerName;
            currentPlayerText.text = $"Current Player: {playerName}";
            currentPlayerText.color = player == Player.X ? Color.red : Color.blue;
        }
    }

    //Show if it's AI's turn
    public void SetAITurnIndicator(bool active)
    {
        if (aiTurnIndicator != null)
        {
            aiTurnIndicator.SetActive(active);
        }
    }

    //Game result
    public void ShowGameResult(GameState state, int xWins, int oWins, int draws)
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
        }
        
        string resultMessage = state switch
        {
            GameState.XWin => $"{xPlayerName} Wins!",
            GameState.OWin => $"{oPlayerName} Wins!",
            GameState.Draw => "Draw!",
            _ => "Game in progress"
        };
        
        if (resultText != null)
        {
            resultText.text = resultMessage;
            resultText.color = state == GameState.XWin ? Color.red : 
                              state == GameState.OWin ? Color.blue : Color.gray;
        }
        
        UpdateStatsText(xWins, oWins, draws);
    }

    //Update text
    private void UpdateStatsText(int xWins, int oWins, int draws)
    {
        if (statsText != null)
        {
            statsText.text = $"Statistics: {xPlayerName}wins {xWins} | {oPlayerName}wins {oWins} | Draw {draws}";
        }
    }

    //Invalid movement warning
    public void ShowInvalidMoveWarning()
    {
        Debug.LogWarning("Invalid Movement!");    
    }
    

    //Reset UI
    public void ResetUI()
    {
        if (resultPanel != null)
        {
            resultPanel.SetActive(false);
        }
        
        if (aiTurnIndicator != null)
        {
            aiTurnIndicator.SetActive(false);
        }
    }

    private void HandleRestartClick()
    {
        OnRestartGame?.Invoke();
    }

    //AI first toggle
    private void HandleAIFirstToggle(bool isOn)
    {
        OnToggleAI?.Invoke(isOn);
    }
}