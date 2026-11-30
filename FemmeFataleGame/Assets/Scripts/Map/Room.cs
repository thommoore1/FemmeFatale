using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(BoxCollider2D))]
public class Room : MonoBehaviour
{
    public static readonly List<Room> All = new List<Room>();

    public string playerTag = "Player";

    public bool Visited { get; private set; }
    public BoxCollider2D Area { get; private set; }
    public Vector2 Center => Area.bounds.center;
    public Vector2 Size => Area.bounds.size;

    public readonly HashSet<MapItem> Items = new HashSet<MapItem>();
    public readonly List<MapDoor> Doors = new List<MapDoor>();

    void Awake()
    {
        Area = GetComponent<BoxCollider2D>();
        Area.isTrigger = true;
        All.Add(this);
    }

    void Start()
    {
        // Doors sit on room edges, so pad the bounds a little.
        Bounds padded = Area.bounds;
        padded.Expand(0.3f);
        foreach (var door in FindObjectsByType<MapDoor>(FindObjectsSortMode.None))
            if (padded.Contains(door.transform.position))
                Doors.Add(door);
    }

    void OnDestroy() => All.Remove(this);

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Collided with room {other.tag}");
        if (!other.CompareTag(playerTag)) return;
        Visited = true;
        MapEvents.RaiseRoomEntered(this);
        Debug.Log("ROOM ENTERED");
    }

    public static Room FindAt(Vector2 worldPos)
    {
        foreach (var r in All)
            if (r.Area.OverlapPoint(worldPos)) return r;
        return null;
    }
}
