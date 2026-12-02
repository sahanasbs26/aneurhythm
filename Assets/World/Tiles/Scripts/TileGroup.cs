using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Should be attached to a Grid gameObject.
/// TODO:
/// Give poses to tilegroup
///     * postiions and rotations, as a list to iterate through
///     * record initial position, set to different pose
/// Record positions in tiles
///     * Record initial position
///     * On pose change, record new position and rotation
///     * (On pose change will also restitch outer connections)
///     * Refactor transform.position to use new position/rotation
/// Rewrite arrayManager to use tilegroups
///     * Change stitch function to accept groups of tiles to search through
///         *  Take small group to search thru all tiles, search thru a second super group
///         * Search thru all groups from smallest to largest? 
/// </summary>
public class TileGroup : MonoBehaviour
{
    protected Quaternion _initialRotation;
    public Quaternion initialRotation => _initialRotation;
    protected Vector3 _initialPosition;
    public Vector3 initialPosition => _initialPosition;

    [Tooltip("Pivot for pose rotations, relative to the 0,0 point of the Grid")]
    [SerializeField] protected Vector3 _localPivot;
    public Vector3 pivot => _initialPosition + _localPivot;
    [SerializeField] protected Pose[] _poses;

    protected int _poseIndex = 0;
    public int poseIndex => _poseIndex;
    public Pose pose => _poses[_poseIndex];
    public Vector3 position => pivot + rotation * (pose.position - pivot);
    public Quaternion rotation => pose.rotation;

    [SerializeField] public Grid grid;

    [SerializeField, HideInInspector]
    Tilemap[] tilemapLevels;

    [SerializeField] List<GameplayTile> _tiles;
    public List<GameplayTile> tiles => _tiles;

    [SerializeField] List<TileGroup> connectedTileGroups; 
    protected List<GameplayTile> neighborTiles;

    static Color[] rainbow = new Color[]{Color.white, Color.red, Color.orange, Color.yellow, Color.green, Color.blue, Color.purple, Color.black};

    void OnDrawGizmosSelected()
    {
        Color prevColor = Gizmos.color;
        Gizmos.color = Color.darkBlue;
        Gizmos.DrawRay(pivot + Vector3.down, Vector3.up * 5f);

        if (_poses != null)
        {   
            
            for (int i = 0; i < _poses.Length; i++)
            {
                Gizmos.color = rainbow[i];
                Pose pose = _poses[i];
                Vector3 p = pose.position;
                Quaternion r = pose.rotation;

                Vector3 pAboutPivot = pivot + r * (p - pivot);
                Gizmos.DrawRay(pAboutPivot, r * Vector3.right);
                Gizmos.DrawSphere(pAboutPivot, 0.1f);

                if (_tiles != null)
                {
                    foreach (GameplayTile tile in _tiles)
                    {
                        if (tile != null)
                        {
                            Gizmos.DrawWireCube(tile.CalculatePosition(pAboutPivot, r), Vector3.one);
                        } else
                        {
                            Debug.LogWarning(this + " DrawWireCube: tile not initialized");
                        }
                    }
                } else
                {
                    Debug.LogWarning("Initialize " + this + " to show pose positions");
                }
            }
        }

        Gizmos.color = prevColor;  
    }

    void Awake()
    {
        if (grid == null)
        {
            Debug.LogWarning(this + ": Grid field not serialized. Attempting to GetComponent");
            if (!gameObject.TryGetComponent<Grid>(out grid))
            {
                Debug.LogError("Error: Grid not attached to TileGroup");
            }
        }

    }

    public virtual void OnStart()
    {
        
    }

    void OnValidate()
    {
        if (transform.position != _initialPosition || transform.rotation != _initialRotation)
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
        }
        if (_poses == null || _poses.Length < 1)
        {
            _poses = new Pose[]{new Pose(transform.position, transform.rotation)};
        } else if (_poses[0].position != transform.position || _poses[0].rotation != transform.rotation)
        {
            Debug.LogWarning("TileGroup: Changed first pose to transform position");
            _poses[0].SetPose(transform.position, transform.rotation);
        }
    }

    /// <summary>
    /// Must be called after all tiles in the TileGroups of connectedTileGroups have been initialized 
    /// </summary>
    public void InitializeGroup()
    {
        //Set connecting tiles within group
        neighborTiles = new List<GameplayTile>();
        ArrayManager.SetTileNeighbors(_tiles, _tiles);
        if (connectedTileGroups != null)
        {
            foreach(TileGroup group in connectedTileGroups)
            {
                neighborTiles.AddRange(group.tiles);
            }
        }
        _poseIndex = 0;
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
        ChangeStitchPose(_poseIndex);
        SetVisualPosition();
    }

    /// <summary>
    /// Initialize child tiles and compile them into a list
    /// </summary>
    public void InitializeTiles()
    {
        _initialPosition = transform.position;
        _initialRotation = transform.rotation;
        _tiles = new List<GameplayTile>();
        tilemapLevels = grid.GetComponentsInChildren<Tilemap>(); 
        foreach (Tilemap tilemap in tilemapLevels)
        {
            GameplayTile[] levelTiles = tilemap.GetComponentsInChildren<GameplayTile>();
            //Debug.Log("Found tilemap: " + tilemap.name + " with " + levelTiles.Length + " tiles");
            foreach (GameplayTile tile in levelTiles)
            {
                tile.Initialize(this);
                //Vector3 pos = tile.position;
                //Debug.Log("Found tile at pos: " + pos);
            }
            _tiles.AddRange(levelTiles);
        }
    }

    [ContextMenu("Initialize")]
    void InitializeTilesFromEditor()
    {
        InitializeTiles();
        #if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
        #endif
    }


    /// <summary>
    /// Changes simulated pose and connections between blocks without yet setting the transform's position
    /// </summary>
    /// <param name="newIndex"></param>
    protected virtual void ChangeStitchPose(int newIndex)
    {
        _poseIndex = newIndex;

        StitchNeighbors();
    }

    /// <summary>
    /// Sets transform's position and rotation to its simulated position (based off current pose).
    /// </summary>
    public void SetVisualPosition()
    {
        transform.position = position;
        transform.rotation = rotation;
    }

    protected void StitchNeighbors()
    {
        if (connectedTileGroups != null && neighborTiles != null)
        {
            ArrayManager.SetTileNeighbors(_tiles, neighborTiles);
        }
    }

    public static implicit operator string(TileGroup tileGroup)
    {
        return $"TileGroup {tileGroup.gameObject.name}";
    }
}

[Serializable]
public struct Pose
{
    [SerializeField] Vector3 _position;
    [SerializeField] Vector3 _eulerAngles;
    
    [Tooltip("Zero indexed beat of pose")]
    [SerializeField] int _beat;

    public Pose(Vector3 pos, Quaternion rotation, int beat = 0)
    {
        _position = pos;
        _eulerAngles = rotation.eulerAngles;
        _beat = beat;
    }

    public void SetPose(Vector3 pos, Quaternion rotation)
    {
        _position = pos;
        _eulerAngles = rotation.eulerAngles;
    }

    public Vector3 position => _position;
    public Quaternion rotation => Quaternion.Euler(_eulerAngles);
    public int beat => _beat;
}
