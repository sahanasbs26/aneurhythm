using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Controls movement of an individual player
/// Needs an attached PlayerManager object
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Tooltip("If true, will control player 2, otherwise controls player 1")]
    //stupid but it works
    [SerializeField] bool isPlayer2 = false;
    public const float defaultMoveTime = 0.2f;

    [SerializeField] Vector3 basePosition = Vector3Int.zero;
    [SerializeField] Vector3 baseOffset = new(0.5f, 0, 0.5f);
    [SerializeReference] GameplayTile startingTile;
    TileSurface currentSurface;
    [SerializeField] PlayerManager playerManager;

    [SerializeField] PlayerAnimations playerAnimations;

    //Handles interpolation coroutine
    Coroutine moveCoroutine = null;
    TileSurface currentDestination;

    Quaternion moveDirectionRotation = Quaternion.identity;

    [NonSerialized] public bool hasEnteredWinTile;
    public UnityEvent onEnterWinTile;

    void Awake()
    {
        if (!IsValid()) return;
    }

    void Update()
    {
        if (moveCoroutine != null) return;
        transform.position = WorldSurfacePosition(currentSurface);
        transform.rotation = WorldSurfaceRotation(currentSurface);
    }

    public void Initialize()
    {
        currentSurface = startingTile.surfaces[0];
        transform.position = WorldSurfacePosition(currentSurface);
        transform.rotation = WorldSurfaceRotation(currentSurface);
    }

    /// <summary>
    /// Moves player to specified position in array coordinates
    /// </summary>
    /// <param name="arrayCoordinates"></param>
    void MovePlayer(TileSurface surface)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            transform.position = WorldSurfacePosition(currentDestination);
            transform.rotation = WorldSurfaceRotation(currentDestination);
        }
        moveCoroutine = StartCoroutine(LerpToSurface(surface));
    }

    /// <summary>
    /// Interpolates movement to a new position and rotation. Call as a coroutine.
    /// </summary>
    IEnumerator LerpToSurface(TileSurface surface, float moveDuration = defaultMoveTime)
    {
        float elapsedTime = 0;
        currentDestination = surface;

        Vector3 initialPos = transform.position;

        //Save initial rotation for linear interpolation
        Quaternion initialRotation = transform.rotation;

        //Set initial position for a spherical interpolation (interpolates between two vectors treated as rays along a sphere; must therefore adjust for center pos)
        // Vector3 center = (finalPos + initialPos) * 0.5f;
        // center -= Vector3.up * (finalPos - initialPos).magnitude / 2.0f;
        // Vector3 initialRelCenter = initialPos - center;
        // Vector3 finalRelCenter = finalPos - center;

        while (elapsedTime < moveDuration)
        {
            float t = elapsedTime / moveDuration;

            // transform.position = center + Vector3.Slerp(initialRelCenter, finalRelCenter, t);
            transform.position = Vector3.Lerp(initialPos, WorldSurfacePosition(currentDestination), t);

            transform.rotation = Quaternion.Lerp(initialRotation, WorldSurfaceRotation(currentDestination), t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = WorldSurfacePosition(currentDestination);
        transform.rotation = WorldSurfaceRotation(currentDestination);
        moveCoroutine = null;
    }

    /// <summary>
    /// Translates an InputValue to a player movement
    /// </summary>
    public void OnMove(InputValue value)
    {
        if (currentSurface == null)
        {
            Debug.LogError("OnMove " + this + ": currentSurface is null");
            return;
        }
        //Debug.Log("Position: " + currentSurface.parent.arrayPosition);
        //Debug.Log("Ports: " + currentSurface.ports);
        //return;
        Vector2 rawInput = value.Get<Vector2>();
        rawInput.x *= -1; //Invert so "D" or "Right" is positive
        Vector3Int direction = Vector3Int.FloorToInt(rawInput);
        if (ArrayManager.FindMoveableTarget(currentSurface, direction, out TileSurface targetSurface))
        {
            //Debug.Log($"Moving to array {gridPosition} world{WorldUtils.ArrayToWorldCoordinates(gridPosition)} with offset {currentSurface.mount.offset} and rotation {currentSurface.mount.rotation}");
            
            moveDirectionRotation = Quaternion.LookRotation(WorldUtils.ArrayToWorldCoordinates((Vector3)rawInput));
            //moveDirectionRotation = Quaternion.Inverse(currentSurface.transform.rotation) * Quaternion.LookRotation(WorldUtils.ArrayToWorldCoordinates((Vector3)rawInput));
            playerAnimations.WalkForDuration(defaultMoveTime);
            MovePlayer(targetSurface); 
            currentSurface = targetSurface;
        }
    }

    //Offset of player on its tile
    Vector3 LocalOffset(TileSurface s) => s.mount.offset + baseOffset + new Vector3(0.5f, 0.5f, 0.5f);
    Quaternion LocalRotation(TileSurface s) => s.mount.rotation * moveDirectionRotation * Quaternion.Inverse(s.parentTile.initialRotation); 
    Vector3 WorldSurfacePosition(TileSurface s) => s.transform.position + s.transform.rotation * LocalOffset(s);
    Quaternion WorldSurfaceRotation(TileSurface s) => s.transform.rotation * LocalRotation(s);

    /// <summary>
    /// Checks whether serialized fields are set properly
    /// </summary>
    bool IsValid()
    {
        bool isError = false;
        if (playerManager == null)
        {
            Debug.LogError($"Error in {(string)this}: playerManager is not assigned");
            isError = true;
        }
        if (startingTile == null)
        {
            Debug.LogError($"Error in {(string)this}: startingTile is not assigned");
            isError = true;
        }
        if (playerAnimations == null)
        {
            Debug.LogError($"Error in {(string)this}: playerAnimations is not assigned");
            isError = true;
        }
        return isError;
    }

    void OnValidate()
    {
        //MoveToStartingSurface();
    }

    void MoveToStartingSurface()
    {
        if (startingTile != null && basePosition != startingTile.position)
        {
            transform.position = WorldSurfacePosition(startingTile.surfaces[0]);
            transform.rotation = WorldSurfaceRotation(startingTile.surfaces[0]);
            basePosition = startingTile.position;
        }
    }

    public static implicit operator string(PlayerController player)
    {
        return $"PlayerController(Name=\"{player.name}\")";
    }
}
