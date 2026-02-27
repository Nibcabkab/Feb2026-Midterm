using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        IntroCutscene,          //Play the beginning cutscene
        RoomOneStart,           //Set up our level to get ready for play
        RoomOneInProgress,      //Play state
        RoomOneClear,           //
        RoomTwoStart,           //Set up our level to get ready for play
        RoomTwoInProgress,      //Play state
        RoomTwoClear,           //
        RoomThreeStart,         //Set up our level to get ready for play
        RoomThreeInProgress,    //Play state
        RoomThreeClear,         //
        GameOver,               //Game over sequence
        GameEnd                 //End Game Sequence
    }

    private static GameManager _instance;

    private GameState _currentState;
    private bool _isInputActive = true;
    private UIManager _uiManager;
    private SceneChanger _sceneChanger;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    public void IntroCutsceneComplete()
    {
        ChangeState(GameState.RoomOneStart);
    }

    public void GameComplete()
    {
        ChangeState(GameState.GameEnd);
    }

    public static GameManager GetInstance()
    {
        return _instance;
    }

    public bool IsInputActive()
    {
        return _isInputActive;
    }

    private void Start()
    {
        _sceneChanger = FindFirstObjectByType<SceneChanger>();
        _uiManager = GetComponent<UIManager>();

        // set the initial state of the game
        ChangeState(GameState.IntroCutscene);
    }

    public void ChangeState(GameState state)
    {
        _currentState = state;

        switch (_currentState)  
        {
            case GameState.IntroCutscene:
                IntroCutscene();
                break;
            case GameState.RoomOneStart:
                RoomOneStart();
                break;
            case GameState.RoomOneInProgress:
                RoomOneInProgress();
                break;
            case GameState.RoomOneClear:
                RoomOneClear();
                break;
            case GameState.RoomTwoStart:
                RoomTwoStart();
                break;
            case GameState.RoomTwoInProgress:
                RoomTwoInProgress();
                break;
            case GameState.RoomTwoClear:
                RoomTwoClear();
                break;
            case GameState.RoomThreeStart:
                RoomThreeStart();
                break;
            case GameState.RoomThreeInProgress:
                RoomThreeInProgress();
                break;
            case GameState.RoomThreeClear:
                RoomThreeClear();
                break;
            case GameState.GameOver:
                GameOver();
                break;
            case GameState.GameEnd:
                GameEnd();
                break;
            default:
                Debug.LogError("Error! No valid state");
                break;
        }
    }

    private void IntroCutscene()
    {
        Debug.Log("Begin Intro cutscene!");
        _isInputActive = false;

        IntroCutsceneComplete();
    }

    private void RoomOneStart()
    {
        Debug.Log("Now starting Room 1");
        _isInputActive = true;

        ChangeState(GameState.RoomOneInProgress);
    }

    private void RoomOneInProgress()
    {
        Debug.Log("Room 1 is now in progress");
    }

    private void RoomOneClear()
    {
        Debug.Log("Room 1 has been cleared");

        ChangeState(GameState.RoomTwoStart);
    }

    private void RoomTwoStart()
    {
        Debug.Log("Now starting Room 2");

        ChangeState(GameState.RoomTwoInProgress);
    }

    private void RoomTwoInProgress()
    {
        Debug.Log("Room 2 is now in progress");
    }

    private void RoomTwoClear()
    {
        Debug.Log("Room 2 has been cleared");

        ChangeState(GameState.RoomThreeStart);
    }

    private void RoomThreeStart()
    {
        Debug.Log("Now starting Room 3");

        ChangeState(GameState.RoomThreeInProgress);
    }

    private void RoomThreeInProgress()
    {
        Debug.Log("Room 3 is now in progress");
    }

    private void RoomThreeClear()
    {
        Debug.Log("Room 3 has been cleared");

        ChangeState(GameState.GameEnd);
    }

    private void GameOver()
    {
        Debug.Log("Game Over");
        _isInputActive = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _uiManager.FadeToGameOver();
    }

    private void GameEnd()
    {
        Debug.Log("Game End");
        _isInputActive = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        _uiManager.FadeToGameEnd();
    }
}
