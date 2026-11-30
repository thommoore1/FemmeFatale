using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MapUI : MonoBehaviour
{
    public GameObject panel;
    public RectTransform content;
    public Key toggleKey = Key.M;

    [Header("Look")]
    public float pixelsPerUnit = 10f;
    public Color roomColor = new Color(0.2f, 0.2f, 0.25f, 0.9f);
    public Color currentRoomColor = new Color(0.35f, 0.35f, 0.5f, 0.95f);
    public Color doorColor = new Color(0.8f, 0.3f, 0.2f);
    public Sprite roomSprite, doorSprite;
    public Vector2 doorIconSize = new Vector2(8, 8);
    public Vector2 itemIconSize = new Vector2(6, 6);

    readonly Dictionary<Room, RectTransform> views = new Dictionary<Room, RectTransform>();
    Room currentRoom;

    void OnEnable()
    {
        MapEvents.RoomEntered += OnRoomEntered;
        MapEvents.MapChanged += RedrawAll;
    }

    void OnDisable()
    {
        MapEvents.RoomEntered -= OnRoomEntered;
        MapEvents.MapChanged -= RedrawAll;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb[toggleKey].wasPressedThisFrame)
            panel.SetActive(!panel.activeSelf);
    }

    void OnRoomEntered(Room room)
    {
        currentRoom = room;
        RedrawAll();
    }

    void RedrawAll()
    {
        foreach (var room in Room.All)
            if (room.Visited) Draw(room);

        // Keep the current room centered in the window.
        if (currentRoom != null)
            content.anchoredPosition = -currentRoom.Center * pixelsPerUnit;
    }

    void Draw(Room room)
    {
        if (!views.TryGetValue(room, out var view))
        {
            view = MakeImage(content, room.name, roomColor, roomSprite, Vector2.zero, Vector2.zero);
            views[room] = view;
        }

        view.anchoredPosition = room.Center * pixelsPerUnit;
        view.sizeDelta = room.Size * pixelsPerUnit;
        view.GetComponent<Image>().color = room == currentRoom ? currentRoomColor : roomColor;

        // Rebuild children (doors + items) from current state.
        for (int i = view.childCount - 1; i >= 0; i--) Destroy(view.GetChild(i).gameObject);

        foreach (var door in room.Doors)
        {
            if (door == null || door.IsOpen) continue;   // opened doors disappear
            MakeImage(view, "Door", doorColor, doorSprite,
                ((Vector2)door.transform.position - room.Center) * pixelsPerUnit, doorIconSize);
        }

        foreach (var item in room.Items)
        {
            if (item == null || item.IsHeld) continue;
            MakeImage(view, "Item", item.mapColor, item.mapIcon,
                ((Vector2)item.transform.position - room.Center) * pixelsPerUnit, itemIconSize);
        }
    }

    static RectTransform MakeImage(Transform parent, string name, Color color, Sprite sprite,
                                   Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.color = color;
        img.sprite = sprite;
        img.raycastTarget = false;
        return rt;
    }
}