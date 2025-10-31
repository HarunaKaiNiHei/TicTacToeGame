using UnityEngine;
using UnityEngine.Events;


public class TicTacToeCell : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer cellRenderer;
    [SerializeField] private GameObject xPrefab;
    [SerializeField] private GameObject oPrefab;
    [SerializeField] private float yOffset = 0.02f;

    [Header("Settings")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private Color hoverColor = Color.green;
    [SerializeField] private Color disabledColor = Color.gray;
    
    private int cellIndex;
    private Player currentPlayer = Player.None;
    private bool isInteractable = true;
    
    private UnityAction<int> onClickCallback;

    private GameObject currentSymbol; 

    //Initialization
    public void Initialize(int index, UnityAction<int> clickCallback)
    {
        cellIndex = index;
        onClickCallback = clickCallback;
        ResetCell();
    }

    //Set player
    public void SetPlayer(Player player)
    {
        if (currentPlayer == player) return;
    
        currentPlayer = player;
    
        //Clear current symbol (X/0)
        if (currentSymbol != null)
        {
            Destroy(currentSymbol);
            currentSymbol = null;
        }
    
        //Instantiate new symbol according to the current player
        if (currentPlayer != Player.None)
        {
            GameObject prefabToUse = currentPlayer == Player.X ? xPrefab : oPrefab;
            if (prefabToUse != null)
            {
                currentSymbol = Instantiate(prefabToUse, transform);
                currentSymbol.transform.localPosition = new Vector3(0, yOffset, 0);
                currentSymbol.transform.localRotation = Quaternion.identity;
            }
        }
    }

    public void SetInteractable(bool interactable)
    {
        isInteractable = interactable;
    }

    public void ResetCell()
    {
        currentPlayer = Player.None;
    

        if (currentSymbol != null)
        {
            Destroy(currentSymbol);
            currentSymbol = null;
        }
    }


    private void OnMouseDown()
    {
        if (!isInteractable) return;
        if (currentPlayer != Player.None) return;
        
        onClickCallback?.Invoke(cellIndex);
    }

    //Mouse hover effect
    private void OnMouseEnter()
    {
        if (!isInteractable) return;
        if (currentPlayer != Player.None) return;
    
        if (cellRenderer != null)
        {
            cellRenderer.material.color = hoverColor;
        }
    }

    //Mouse exit effect
    private void OnMouseExit()
    {
        if (!isInteractable) return;
        
        if (cellRenderer != null)
        {
            cellRenderer.material.color = isInteractable ? normalColor : disabledColor;
        }
    }
}