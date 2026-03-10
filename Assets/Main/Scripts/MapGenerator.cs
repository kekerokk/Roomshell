using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class MapGenerator : IDisposable {
    public Transform container { get; private set; }
    
    [Inject] RoomGenerator _roomGenerator;
    MapConfig _config;
    List<CMSEntity> _roomsVariables;
    
    Dictionary<Vector2Int, Room> _map;
    
    [Inject]
    public void Initialize(MapConfig config) {
        _config = config;
        _map = new(_config.mapSize.x * _config.mapSize.y);
        container = new GameObject("Map").transform;
        _roomsVariables = CMS.GetAllWith<TagRoom>();
    }

    [ContextMenu(nameof(Create))]
    public Dictionary<Vector2Int, Room> Create() {
        Clear();
        var _mapSize = _config.mapSize;
        
        for (int x = 0; x < _mapSize.x; x++) {
            for (int y = 0; y < _mapSize.y; y++) {
                Room room = _roomGenerator.Create();
                room.SetCoords(new(x, y));
                room.transform.SetParent(container);
                room.transform.position = new Vector3(room.size.x * x, room.size.y * y);
                _map[room.coord] = room;
                
                AddModel(room);
            }
        }

        ConfigureWays();

        return _map;
    }
    public Room CreateAt(Vector2Int coords) {
        Room room = _roomGenerator.Create();
        room.SetCoords(coords);
        room.transform.SetParent(container);
        room.transform.position = new Vector3(room.size.x * coords.x, room.size.y * coords.y);
        _map[room.coord] = room;
                
        AddModel(room);

        List<Vector2Int> closedWalls = new(4);

        foreach ((Vector2Int pos, Transform wall) in room.walls) {
            if (wall.gameObject.activeSelf) closedWalls.Add(pos);
        }

        Vector2Int one = closedWalls[Random.Range(0, closedWalls.Count)];
        closedWalls.Remove(one);
        Vector2Int two = closedWalls[Random.Range(0, closedWalls.Count)];

        room.SetWallActive(one, false);
        room.SetWallActive(two, false);

        return room;
    }
    void AddModel(Room room) {
        if (room.coord == Vector2Int.zero) {
            room.Init(CMS.Get("EmptyRoom"));
            return;
        }
        if (room.coord == new Vector2Int(_config.mapSize.x - 1,_config.mapSize.y - 1)) {
            Debug.Log($"Hello?");
            room.Init(CMS.Get("EndRoom"));
            Debug.Log($"{room.model.id}");
            return;
        }

        room.Init(_roomsVariables[Random.Range(0, _roomsVariables.Count)]);
    }
    void ConfigureWays() {
        Vector2Int mapSize = _config.mapSize;
        Dictionary<Vector2Int, bool> visited = new(mapSize.x * mapSize.y);
        for (int x = 0; x < mapSize.x; x++) {
            for (int y = 0; y < mapSize.y; y++) {
                visited.Add(new(x, y), false);
            }
        }
        Stack<Vector2Int> stack = new();
        List<Vector2Int> neighbors = new(4);
            
        Vector2Int start = Vector2Int.zero;
        stack.Push(start);
        visited[start] = true;
        int maxIters = 20000, iters = 0;

        while (stack.Count > 0 && iters <= maxIters) {
            Vector2Int current = stack.Peek();
            FindUnvisitedNeighbors(current);

            if (neighbors.Count > 0) {
                Vector2Int randomNeighbor = neighbors[Random.Range(0, neighbors.Count)];
                
                // connect
                Vector2Int dir = randomNeighbor - current;
                _map[current].SetWallActive(dir,false);
                _map[randomNeighbor].SetWallActive(-dir,false);
                
                stack.Push(randomNeighbor);
                visited[randomNeighbor] = true;
            } else stack.Pop();

            iters++;
        }

        _map[Vector2Int.zero].SetWallActive(Vector2Int.up, false);
        _map[Vector2Int.zero].SetWallActive(Vector2Int.right,false);

        _map[Vector2Int.zero.PlusY(1)].SetWallActive(-Vector2Int.up, false);
        _map[Vector2Int.zero.PlusX(1)].SetWallActive(-Vector2Int.right, false);
        
        // Opening random doors
        List<Vector2Int> closedWalls = new(4);
        for (int x = 1; x < mapSize.x - 1; x++) {
            for (int y = 1; y < mapSize.y - 1; y++) {
                closedWalls.Clear();

                foreach ((Vector2Int pos, Transform wall) in _map[new(x,y)].walls) {
                    if (wall.gameObject.activeSelf) closedWalls.Add(pos);
                }

                // closedWalls[Random.Range(0, closedWalls.Count)].gameObject.SetActive(false);
                _map[new(x, y)].SetWallActive(closedWalls[Random.Range(0, closedWalls.Count)], false);
            }
        }

        void FindUnvisitedNeighbors(Vector2Int coord) {
            neighbors.Clear();

            if (coord.x > 0 && visited[coord.MinusX(1)] == false) neighbors.Add(coord.MinusX(1));
            if (coord.y > 0 && visited[coord.MinusY(1)] == false) neighbors.Add(coord.MinusY(1));
            if (coord.x < mapSize.x - 1 && visited[coord.MinusX(-1)] == false) neighbors.Add(coord.MinusX(-1));
            if (coord.y < mapSize.y - 1 && visited[coord.MinusY(-1)] == false) neighbors.Add(coord.MinusY(-1));
        }
    }
    void Clear() {
        foreach ((Vector2Int pos, Room room) in _map) {
            Object.Destroy(room.gameObject);
        }
        _map.Clear();
    }

    public void Dispose() { }
}
