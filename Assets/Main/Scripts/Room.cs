using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Room : SerializedMonoBehaviour {
    [ShowInInspector] public Dictionary<Vector2Int, Transform> walls { get; private set; } = new(4);
    [ShowInInspector] public Dictionary<Vector2Int, bool> wallsStatus { get; private set; } = new(4) {
        {Vector2Int.up, true},
        {Vector2Int.down, true},
        {Vector2Int.right, true},
        {Vector2Int.left, true},
    };
    [ShowInInspector] public CMSEntity model { get; private set; }

    [ShowInInspector] public ModifiersContainer modifiers { get; private set; } = new();
    public Vector3 size {
        get {
            var mesh = GetComponent<MeshFilter>().sharedMesh;
            return mesh.bounds.size;
        }
    }
    [ShowInInspector] public Vector2Int coord { get; private set; }

    public event Action OnPlayerEnter = delegate { };
    public event Action OnPlayerExit = delegate { };

    MeshRenderer _meshRenderer;
    RoomView _view;

    public void Init(CMSEntity model) {
        this.model = model;
        if (model.Is(out TagRoomColor clr)) _meshRenderer.material.color = clr.color;
    }

    public void AddWall(Vector2Int dir, Transform door) => walls[dir] = door;
    public void SetView(RoomView view) => _view = view;
    public void SetMeshRenderer(MeshRenderer render) => _meshRenderer = render;
    public void SetWallActive(Vector2Int dir, bool show) {
        walls[dir].gameObject.SetActive(show);
        wallsStatus[dir] = show;
    }
    public void SetCoords(Vector2Int coords) => coord = coords;
    public void CloseAllWalls() {
        foreach (KeyValuePair<Vector2Int,Transform> wall in walls) {
            wall.Value.gameObject.SetActive(true);
        }
    }
    public void RestoreWalls() {
        foreach (KeyValuePair<Vector2Int,Transform> wall in walls) {
            wall.Value.gameObject.SetActive(wallsStatus[wall.Key]);
        }
    }
    public void Disable() {
        
    }

    public void RefreshView() {
        foreach (EntityComponentDefinition comp in model.components) {
            if (comp is IAffectDescription af) _view.AddRoomSign(af.icon);
            if (comp is IAffectDirectionDescription afDir) _view.AddDirectionView(afDir.side, afDir.direction);
        }   
        foreach (EntityComponentDefinition comp in modifiers.container) {
            if (comp is IAffectDescription af) _view.AddRoomSign(af.icon);
            if (comp is IAffectDirectionDescription afDir) _view.AddDirectionView(afDir.side, afDir.direction);
        }
    }
    void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.TryGetComponent(out Player player)) {
            print("Player Enter");
            OnPlayerEnter.Invoke();
        }
    }
    void OnTriggerExit2D(Collider2D other) {
        if (other.gameObject.TryGetComponent(out Player player)) {
            print("Player Exit");
            OnPlayerExit.Invoke();
        }
    }
}

