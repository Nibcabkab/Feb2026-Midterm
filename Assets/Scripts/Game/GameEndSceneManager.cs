using UnityEngine;

public class GameEndSceneManager : MonoBehaviour
{
    void Start()
    {
        GameManager.GetInstance().ChangeState(GameManager.GameState.RoomOneStart);
    }

}
