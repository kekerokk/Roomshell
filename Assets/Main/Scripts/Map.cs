using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

public class Map {
    [Inject, ShowInInspector] MapGenerator _generator;
    [Inject] Interactor _interactor;
    [ShowInInspector] public Dictionary<Vector2Int, Room> rooms { get; private set; }

    public event Action<Room> OnPlayerEnterRoom = delegate { };
    public event Action<Room> OnPlayerExitRoom = delegate { };
    public Vector2Int size { get; private set; }
    public Vector2Int roomSize { get; private set; }

    [Inject]
    public void Init(MapConfig conf, RoomConstructConfig roomsConfig) {
        size = conf.mapSize;
        roomSize = roomsConfig.size;
    }

    public void CreateNew() {
        rooms = _generator.Create();
        foreach ((Vector2Int pos, Room room) in rooms) {
            room.OnPlayerEnter += () => PlayerEnterRoom(room);
            room.OnPlayerExit += () => PlayerExitRoom(room);
        }
    }
    void PlayerEnterRoom(Room room) => OnPlayerEnterRoom.Invoke(room);
    void PlayerExitRoom(Room room) => OnPlayerExitRoom.Invoke(room);

    public List<Room> GetNearby4(Vector2Int mid) {
        List<Room> neighbors = new(4);
        
        if (rooms.TryGetValue(mid.PlusX(-1), out var r)) neighbors.Add(r);
        if (rooms.TryGetValue(mid.PlusY(-1), out var r2)) neighbors.Add(r2);
        if (rooms.TryGetValue(mid.PlusX(1), out var room)) neighbors.Add(room);
        if (rooms.TryGetValue(mid.PlusY(1), out var room2)) neighbors.Add(room2);

        return neighbors;
    }
    public List<Room>  GetNearby8(Vector2Int mid) {
        List<Room> neighbors = new(8);

        for (int x = -1; x <= 1; x++) {
            for (int y = -1; y <= 1; y++) {
                if(x == 0 && y == 0) continue;
                if(rooms.TryGetValue(new(mid.x + x,mid.y + y), out var room))
                    neighbors.Add(room);
            }
        }

        return neighbors;
    }
    public List<Room> GetRow(Vector2Int mid, Vector2Int direction) {
        bool inHeight = Mathf.Abs(direction.y) > Mathf.Abs(direction.x);
        // Debug.Log($"IsHeight{direction}: {direction.y} > {direction.x}");

        List<Room> availables = new(inHeight ? size.y : size.x);
        foreach ((Vector2Int pos, Room room) in rooms) {
            if (inHeight ? pos.x == mid.x : pos.y == mid.y) availables.Add(room);
        }

        return availables;
    }
    public void MoveRoom(Room room, Vector2Int moveDir, bool removeExisted = false) {
        Vector2Int oldCoords = room.coord;
        Vector2Int newCoords = oldCoords + moveDir;

        room.SetCoords(newCoords);
        if (removeExisted) rooms.Remove(oldCoords);
        rooms[newCoords] = room;
    }
    public bool AddRoom(Vector2Int coords, out Room room) {
        if (rooms.ContainsKey(coords)) {
            Debug.Log($"Room at {coords} already exists");
            room = null;
            return false;
        }

        var rm = room = _generator.CreateAt(coords);
        foreach (var ev in _interactor.GetAll<IOnRoomCreated>()) {
            ev.OnRoomCreate(room);
        }
        room.RefreshView();
        // rooms[coords] = room;
        
        room.OnPlayerEnter += () => PlayerEnterRoom(rm);
        room.OnPlayerExit += () => PlayerExitRoom(rm);

        return room;
    }
}
