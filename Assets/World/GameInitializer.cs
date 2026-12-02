using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    [SerializeField] TileGroup[] tileGroups;
    [SerializeField] PlayerController[] players;

    void OnValidate()
    {
        if (tileGroups == null)
        {
            Debug.LogError("Error in GameInitializer: Make sure tile groups are assigned to the iniitalizer!");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach(TileGroup tileGroup in tileGroups) tileGroup.InitializeTiles();
        foreach(TileGroup tileGroup in tileGroups) tileGroup.InitializeGroup();
        foreach(PlayerController player in players) player.Initialize();
    }

    public void RestartMovingTiles()
    {
        foreach(TileGroup tileGroup in tileGroups)
        {
            tileGroup.OnStart();
        }
    }
}
