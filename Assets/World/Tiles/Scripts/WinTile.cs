using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class WinTile : MonoBehaviour
{
    public static readonly string WinTileTag = "WinTile";

    [SerializeField] BoxCollider collider;

    void OnTriggerEnter(Collider collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.hasEnteredWinTile = true;
            player.onEnterWinTile.Invoke();
            Debug.Log(player.name + " has entered win tile");
        }
    }

    void OnTriggerExit(Collider collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.hasEnteredWinTile = false;
            Debug.Log(player.name + " has left win tile");
        }
    }
}
