using UnityEngine;

public class MapDoor : MonoBehaviour
{
    public bool startsOpen = false;
    public bool IsOpen { get; private set; }

    void Awake() => IsOpen = startsOpen;

    public void SetOpen(bool open)
    {
        if (IsOpen == open) return;
        IsOpen = open;
        MapEvents.RaiseMapChanged();
    }
}
