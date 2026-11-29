using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class FlowFreeGame : MonoBehaviour
{




    // ---------------------------------------------
    //  INSPECTOR
    // ---------------------------------------------
    [Header("References")]

    public FlowFreePuzzle puzzleData;
    public FlowFreeTerminal terminal;
    public FlowFreeUI gameUI;

    [Header("UI Feedback")]
    public TextMeshProUGUI winText;
    public Button resetButton;
    public Button exitButton;





    // ---------------------------------------------
    //  PRIVATE STATE
    // ---------------------------------------------
    private PuzzleData currentPuzzle;
    private Color[,] grid = new Color[5, 5];
    private bool[,] isEndpoint = new bool[5, 5];
    private Color currentDragColor = Color.clear;
    private FlowFreeCell[,] cellRefs = new FlowFreeCell[5, 5];
    private bool puzzleComplete = false;
    private Coroutine completeCoroutine;





    // ---------------------------------------------
    //  UNITY
    // ---------------------------------------------
    void Awake()
    {
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        if (puzzleData != null)
            StartNewGame();

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetPuzzle);

        if (exitButton != null)
            exitButton.onClick.AddListener(ExitMinigame);
    }

    void OnDisable()
    {
        CancelCompleteCoroutine();

        if (resetButton != null)
            resetButton.onClick.RemoveListener(ResetPuzzle);

        if (exitButton != null)
            exitButton.onClick.RemoveListener(ExitMinigame);
    }

    void Update()
    {
        if (puzzleComplete) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitMinigame();
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            FlowFreeCell cell = GetCellUnderMouse();
            if (cell != null && IsInBounds(cell.x, cell.y))
            {
                if (isEndpoint[cell.x, cell.y] || grid[cell.x, cell.y] != Color.clear)
                    currentDragColor = grid[cell.x, cell.y];
            }
        }

        if (Input.GetMouseButton(0) && currentDragColor != Color.clear)
        {
            FlowFreeCell cell = GetCellUnderMouse();
            if (cell != null && IsInBounds(cell.x, cell.y) && !isEndpoint[cell.x, cell.y])
            {
                if (grid[cell.x, cell.y] != currentDragColor && HasAdjacentColor(cell.x, cell.y, currentDragColor))
                {
                    grid[cell.x, cell.y] = currentDragColor;
                    cell.UpdateVisual();
                    CheckCompletion();
                }
            }
        }

        if (Input.GetMouseButtonUp(0))
            currentDragColor = Color.clear;
    }





    // ---------------------------------------------
    //  PUBLIC METHODS
    // ---------------------------------------------
    public void RegisterCell(FlowFreeCell cell)
    {
        if (cell == null || !IsInBounds(cell.x, cell.y)) return;
        cellRefs[cell.x, cell.y] = cell;
    }

    public Color GetCellColor(int x, int y) => IsInBounds(x, y) ? grid[x, y] : Color.clear;
    public bool IsEndpoint(int x, int y) => IsInBounds(x, y) && isEndpoint[x, y];

    public void StartNewGame()
    {
        if (puzzleData == null) return;

        CancelCompleteCoroutine();
        currentPuzzle = puzzleData.GetRandomPuzzle();
        if (currentPuzzle == null) return;

        currentDragColor = Color.clear;
        puzzleComplete = false;

        if (winText != null)
        {
            winText.text = "";
            winText.gameObject.SetActive(false);
        }

        InitializeGrid();

        if (gameUI != null)
            gameUI.DrawGrid(currentPuzzle, this);
    }

    public void ResetPuzzle()
    {
        CancelCompleteCoroutine();

        for (int x = 0; x < 5; x++)
            for (int y = 0; y < 5; y++)
                if (!isEndpoint[x, y])
                    grid[x, y] = Color.clear;

        puzzleComplete = false;
        currentDragColor = Color.clear;

        if (winText != null)
        {
            winText.text = "";
            winText.gameObject.SetActive(false);
        }

        for (int x = 0; x < 5; x++)
            for (int y = 0; y < 5; y++)
                if (cellRefs[x, y] != null)
                    cellRefs[x, y].UpdateVisual();
    }

    public void ExitMinigame()
    {
        CancelCompleteCoroutine();
        if (terminal != null)
            terminal.ForceClose();
    }





    // ---------------------------------------------
    //  PRIVATE METHODS
    // ---------------------------------------------
    bool IsInBounds(int x, int y) => x >= 0 && x < 5 && y >= 0 && y < 5;

    void CancelCompleteCoroutine()
    {
        if (completeCoroutine != null)
        {
            StopCoroutine(completeCoroutine);
            completeCoroutine = null;
        }
    }

    void InitializeGrid()
    {
        for (int x = 0; x < 5; x++)
            for (int y = 0; y < 5; y++)
            {
                grid[x, y] = Color.clear;
                isEndpoint[x, y] = false;
            }

        if (currentPuzzle == null || currentPuzzle.pairs == null) return;

        foreach (ColorPair pair in currentPuzzle.pairs)
        {
            if (pair == null) continue;
            if (IsInBounds(pair.start.x, pair.start.y))
            {
                grid[pair.start.x, pair.start.y] = pair.color;
                isEndpoint[pair.start.x, pair.start.y] = true;
            }
            if (IsInBounds(pair.end.x, pair.end.y))
            {
                grid[pair.end.x, pair.end.y] = pair.color;
                isEndpoint[pair.end.x, pair.end.y] = true;
            }
        }
    }

    bool HasAdjacentColor(int x, int y, Color color)
    {
        if (x > 0 && grid[x - 1, y] == color) return true;
        if (x < 4 && grid[x + 1, y] == color) return true;
        if (y > 0 && grid[x, y - 1] == color) return true;
        if (y < 4 && grid[x, y + 1] == color) return true;
        return false;
    }

    FlowFreeCell GetCellUnderMouse()
    {
        if (EventSystem.current == null) return null;

        PointerEventData pointerData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        foreach (var result in results)
        {
            FlowFreeCell cell = result.gameObject.GetComponent<FlowFreeCell>();
            if (cell != null) return cell;
        }
        return null;
    }

    void CheckCompletion()
    {
        if (currentPuzzle == null || currentPuzzle.solution == null || currentPuzzle.solution.Length < 5) return;

        for (int y = 0; y < 5; y++)
        {
            if (currentPuzzle.solution[y] == null || currentPuzzle.solution[y].Length < 5) return;

            for (int x = 0; x < 5; x++)
            {
                char solChar = currentPuzzle.solution[y][x];
                Color expectedColor = GetColorFromSolutionChar(solChar);
                if (grid[x, y] != expectedColor) return;
            }
        }

        puzzleComplete = true;

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "Puzzle Complete!";
        }

        CancelCompleteCoroutine();
        completeCoroutine = StartCoroutine(CompleteAfterDelay(0.25f));
    }

    IEnumerator CompleteAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        completeCoroutine = null;
        if (!puzzleComplete) yield break;

        if (terminal != null)
            terminal.OnGameComplete();
    }

    Color GetColorFromSolutionChar(char c)
    {
        if (currentPuzzle == null || currentPuzzle.pairs == null || currentPuzzle.solution == null)
            return Color.clear;

        foreach (ColorPair pair in currentPuzzle.pairs)
        {
            if (pair == null || !IsInBounds(pair.start.x, pair.start.y)) continue;
            if (pair.start.y < currentPuzzle.solution.Length && pair.start.x < currentPuzzle.solution[pair.start.y].Length)
            {
                char startChar = currentPuzzle.solution[pair.start.y][pair.start.x];
                if (startChar == c) return pair.color;
            }
        }
        return Color.clear;
    }
}
