using UnityEngine;



public class MapItem : MonoBehaviour
{
    public Color mapColor = Color.yellow;
    public Sprite mapIcon;             

    public bool IsHeld { get; private set; }
    Room room;

    void Start() => Place();

    public void PickUp()
    {
        IsHeld = true;
        Leave();
    }

    public void Drop(Vector2 worldPos)
    {
        transform.position = worldPos;
        IsHeld = false;
        Place();
    }

    void Place()
    {
        room = Room.FindAt(transform.position);
        if (room != null) room.Items.Add(this);
        MapEvents.RaiseMapChanged();
    }

    void Leave()
    {
        if (room != null) room.Items.Remove(this);
        room = null;
        MapEvents.RaiseMapChanged();
    }

    void OnDestroy()
    {
        if (room != null) room.Items.Remove(this);
        MapEvents.RaiseMapChanged();
    }
}
