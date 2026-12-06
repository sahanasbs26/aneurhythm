using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Handles lose & win conditions, and delegates calls to players between the two PlayerControllerObjects.
/// </summary>
///// TODO: Add win state check, add fail state event
///// TODO: Add pause/resume/restart/exit functionality as needed
public class PlayerManager : MonoBehaviour
{
    [SerializeField] BeatManager beatManager;
    [SerializeField] PlayerController player1;
    [SerializeField] PlayerController player2;
    [SerializeField] int startingLives = 3;

    [Tooltip("For debugging; if true allows the player to move off beat")]
    [SerializeField] bool bypassBeatCheck = false;
    int lives;

    public UnityEvent onWin;
    public UnityEvent onLose;
    public UnityEvent<PlayerID> onLoseLife;

    public enum PlayerID {P1, P2};

    bool hasWon = false;

    void Awake()
    {
        if (!isValid()) return;
    }

    void Start()
    {
        lives = startingLives;
        player1.onEnterWinTile.AddListener(OnEnterWinTile);
        player2.onEnterWinTile.AddListener(OnEnterWinTile);
        hasWon = false;
    }

    //TODO: Add win state check
    public void OnMove(InputValue value, PlayerID player)
    {
        float error;
        if (bypassBeatCheck || beatManager.HitBeat(player, out error) && !hasWon)
        {
            (player == PlayerID.P1 ? player1 : player2).OnMove(value);
        } else if (!hasWon)
        {
            //Debug.Log($"{player.HumanName()} Misstep: {error*1000}ms");
            lives--;
            onLoseLife.Invoke(player);
            if (lives == 0)
            {
                onLose.Invoke();
            }
        }
    }

    public void OnEnterWinTile()
    {
        if (player1.hasEnteredWinTile && player2.hasEnteredWinTile)
        {
            Debug.Log("You win!");
            onWin.Invoke();
        }
    }

    public void OnRestart()
    {
        //TODO: Move players to starting tile
        lives = startingLives;
        player1.Initialize();
        player2.Initialize();
    }

    bool isValid()
    {
        bool isError = false;
        if (beatManager == null)
        {
            Debug.LogError($"Error in {(string)this}: beatManager is not assigned");
            isError = true;
        }
        if (player1 == null)
        {
            Debug.LogError($"Error in {(string)this}: player1 is not assigned");
            isError = true;
        }
        if (player2 == null)
        {
            Debug.LogError($"Error in {(string)this}: player2 is not assigned");
            isError = true;
        }
        return isError;
    }

    public static implicit operator string(PlayerManager playerManager)
    {
        return $"PlayerManager({playerManager.gameObject.name})";
    }
}
