using System;

/// Central event hub. Game objects raise events, the map UI listens.
public static class MapEvents
{
    public static event Action<Room> RoomEntered;   // player walked into a room
    public static event Action MapChanged;          // an item or door changed

    public static void RaiseRoomEntered(Room room) => RoomEntered?.Invoke(room);
    public static void RaiseMapChanged() => MapChanged?.Invoke();
}
