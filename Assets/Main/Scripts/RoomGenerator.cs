using System;
using UnityEngine;
using Zenject;

public class RoomGenerator {
    [Inject] RoomConstructConfig _config;

    const int SIDES_COUNT = 4;

    [ContextMenu(nameof(Create))]
    public Room Create() {
        Room room = new GameObject("Room").AddComponent<Room>();
        
        RoomMesh(room, out var vertices);
        WallsMesh(room, vertices);
        CrossMesh(room);
        AddCanvas(room);
        
        int layer = (int)Mathf.Log(_config.layerMask.value, 2);
        foreach (Transform child in room.GetComponentsInChildren<Transform>(true)) {
            child.gameObject.layer = layer;
        }
        room.gameObject.layer = 0;
        room.gameObject.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        
        return room;
    }

    void RoomMesh(Room room, out Vector3[] vertices) {
        room.SetMeshRenderer(room.gameObject.AddComponent<MeshRenderer>());
        room.GetComponent<MeshRenderer>().material = _config.RoomMat;
        
        Vector2Int size = _config.size;
        var meshFilter = room.gameObject.AddComponent<MeshFilter>();
        meshFilter.mesh = new Mesh() {
            name = "Body",
            vertices = vertices = new[] {
                new Vector3(size.x / 2f, size.y / 2f),
                new Vector3(size.x / 2f, -size.y / 2f),
                new Vector3(-size.x / 2f, -size.y / 2f),
                new Vector3(-size.x / 2f, size.y / 2f)
            },
            triangles = new[] { 0, 1, 2, 2, 3, 0 },
            normals = new[] {
                Vector3.back,
                Vector3.back,
                Vector3.back,
                Vector3.back,
            }
        };

        var col = room.gameObject.AddComponent<BoxCollider2D>();
        col.size = new(_config.size.x - 3.5f, _config.size.y - 3.5f);
        col.isTrigger = true;
    }
    void WallsMesh(Room room, Vector3[] vertices) {
        Transform container = new GameObject("sides").transform;
        container.SetParent(room.transform);
        
        for (int i = 0; i < SIDES_COUNT; i++) {
            Vector3 pos1 = vertices[i], pos2 = vertices[i == SIDES_COUNT - 1 ? 0 : i + 1];
            Debug.DrawLine(pos1, pos2, Color.red, 5f);
            Vector3 mid = Vector3.Lerp(pos1, pos2, 0.5f);

            Debug.DrawRay(pos1 + (mid - pos1).normalized * 0.2f, Vector3.back, Color.blue,5f);
            Debug.DrawRay(pos2 + (mid - pos2).normalized * 0.2f, Vector3.back, Color.yellow,5f);
            
            Vector3 dirToCenter = -mid.normalized;
            Debug.DrawRay(mid, dirToCenter, Color.green, 5f);
            
            Vector3 doorRight = mid + (pos1 - mid).normalized * _config.doorWidth / 2f;
            Vector3 doorLeft = mid + (pos2 - mid).normalized * _config.doorWidth / 2f;

            GameObject door = new GameObject("Door" + (i + 1));
            GameObject wall = new GameObject("Side" + (i + 1));
            wall.transform.SetParent(container);
            wall.transform.localPosition = wall.transform.localPosition.WithZ(-0.1f);
            door.transform.SetParent(wall.transform);
            door.transform.localPosition = Vector3.zero;
            door.transform.localPosition = door.transform.localPosition.WithZ(0.05f);
            
            MeshFilter wallMesh = wall.AddComponent<MeshFilter>();
            MeshFilter doorMesh = door.AddComponent<MeshFilter>();
            wall.AddComponent<MeshRenderer>().material = _config.SideMat;
            door.AddComponent<MeshRenderer>().material = _config.DoorMat;

            Vector3[][] wallVertices = new Vector3[2][];
            wallVertices[0] = new[] { pos1, doorRight, pos1 + dirToCenter * _config.wallHeight, doorRight + dirToCenter * _config.wallHeight, };
            wallVertices[1] = new[] { doorLeft, pos2, doorLeft + dirToCenter * _config.wallHeight, pos2 + dirToCenter * _config.wallHeight, };
            Vector3[] doorVertices = new[] {
                doorRight,
                doorLeft,
                doorRight + dirToCenter * _config.doorHeight,
                doorLeft + dirToCenter * _config.doorHeight
            };

            var col = wall.AddComponent<CustomCollider2D>();
            var shape = new PhysicsShapeGroup2D();
            shape.AddBox(wallVertices[0].GetCenter(), wallVertices[0].GetSize());
            shape.AddBox(wallVertices[1].GetCenter(), wallVertices[1].GetSize());
            col.SetCustomShapes(shape);
            
            var doorCol = door.AddComponent<BoxCollider2D>();
            doorCol.offset = doorVertices.GetCenter();
            doorCol.size = doorVertices.GetSize();

            wallMesh.mesh = new Mesh() {
                vertices = Vector3Utils.Combine(wallVertices[0], wallVertices[1]),
                triangles = new[] {
                    0, 1, 2,
                    1, 3, 2,
                    4, 5, 6,
                    5, 7, 6
                }
            };
            doorMesh.mesh = new Mesh() {
                vertices = doorVertices,
                triangles = new[] {
                    0, 1, 2,
                    3, 2, 1
                }
            };

            room.AddWall(-dirToCenter.ToVector2Int(), door.transform);
        }
    }
    void CrossMesh(Room parent) {
        GameObject cross = new GameObject("cross");
        cross.transform.SetParent(parent.transform);
        cross.AddComponent<MeshRenderer>().material = _config.SideMat;
        var mesh = cross.AddComponent<MeshFilter>();
        var col = cross.AddComponent<CustomCollider2D>();

        float crossWidth = _config.crossWidth;
        float crossHeight = _config.crossHeight;

        Vector3[][] crossVertices = new Vector3[2][];
        crossVertices[0] = new[] {
            new Vector3(crossHeight / 2f, crossWidth / 2f),
            new Vector3(crossHeight / 2f, -crossWidth / 2f),
            new Vector3(-crossHeight / 2f, -crossWidth / 2f),
            new Vector3(-crossHeight / 2f, crossWidth / 2f),
        };
        crossVertices[1] = new[] {
            new Vector3(crossWidth / 2f, crossHeight / 2f),
            new Vector3(crossWidth / 2f, -crossHeight / 2f),
            new Vector3(-crossWidth / 2f, -crossHeight / 2f),
            new Vector3(-crossWidth / 2f, crossHeight / 2f),
        };
        int[] triangles = new int[crossVertices.Length * 6];
        Array.Copy(new int[] { 0, 1, 2, 2, 3, 0 }, 0, triangles, 0, 6);
        
        int add = 4;
        for (int i = 6; i < crossVertices.Length * 6; i++) {
            triangles[i] = triangles[i - 6] + add;
        }

        mesh.mesh = new() {
            vertices = Vector3Utils.Combine(crossVertices[0], crossVertices[1]),
            triangles = triangles
            // triangles = new [] {
            //     0,1,2,
            //     2,3,0,
            //     4,5,6,
            //     6,7,4
            // }
        };
        var shape = new PhysicsShapeGroup2D();
        shape.AddBox(crossVertices[0].GetCenter(), crossVertices[0].GetSize());
        shape.AddBox(crossVertices[1].GetCenter(), crossVertices[1].GetSize());
        col.SetCustomShapes(shape);
    }
    void AddCanvas(Room room) {
        RoomView view = GameObject.Instantiate(_config.ViewPrefab, room.transform);
        
        ((RectTransform)view.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _config.size.x - _config.wallHeight * 2f);
        ((RectTransform)view.transform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _config.size.y - _config.wallHeight * 2f);
        
        room.SetView(view);
    }
}
