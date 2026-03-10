using System.Collections;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using Zenject;
public class MoveByDirection : Interaction, IOnEnterRoom {
    [Inject] Map _map;
    float duration = 2f;
    
    public IEnumerator OnEnter(Room room) {
        if (!room.modifiers.Is<TagMoveRoomsByDir>(out var tag)) yield break;

        List<Room> row = _map.GetRow(room.coord + tag.sideDirection, tag.moveDirection);

        // Debug.Log($"MapSize: {_map.size}, RoomSize: {_map.roomSize}");
        //
        // string log = "Availables:";
        // foreach (Room room1 in row) {
        //     log += room1.coord + "; ";
        // }
        // Debug.Log(log);
        
        Vector3 moveDir = tag.moveDirection.ToVector3();
        // Vector3 moveDir = room.transform.TransformDirection(tag.moveDirection.ToVector3());
        Vector2Int moveDirInt = moveDir.ToVector2Int();

        List<Vector2Int> oldPoses = new(), newPoses = new();
        foreach (Room rm in row) {
            oldPoses.Add(rm.coord);
            newPoses.Add(rm.coord + moveDirInt);
        }

        Vector2Int abbadonedPos = new Vector2Int(-99, -99);
        foreach (Vector2Int pos in oldPoses) {
            if(newPoses.Contains(pos)) continue;
            abbadonedPos = pos;
        }
        Vector2Int spawnPos = abbadonedPos - moveDirInt;
        // Vector2Int extremePos = row[0].coord - moveDirInt;
        // float longesDist = 0f;
        // foreach (Room rm in row) {
        //     Vector2Int possibleNewRoomPos = rm.coord - moveDirInt;
        //     // Debug.Log($"Possible:{possibleNewRoomPos} = {rm.coord} - {moveDirInt}");
        //
        //     foreach (Room rm2 in row) {
        //         float dist = (rm2.coord - possibleNewRoomPos).magnitude;
        //         if (dist > longesDist) {
        //             longesDist = dist;
        //             extremePos = possibleNewRoomPos;
        //         }
        //     }
        // }

        // Debug.Log($"New room at: {spawnPos}");
        // Room newRoom = _map.AddRoom(extremePos);
        // row.Add(newRoom);
        
        foreach (Room rm in row) {
            _map.MoveRoom(rm, moveDir.ToVector2Int());
        }

        if (_map.AddRoom(spawnPos, out Room newRoom)) {
            _map.MoveRoom(newRoom, moveDir.ToVector2Int(), true);
            Tween.LocalPosition(newRoom.transform,
                new(newRoom.transform.localPosition + (moveDir * Vector3.Scale(_map.roomSize.ToVector3(), moveDir).magnitude),
                    duration));
        }
        
        foreach (Room rm in row) {
            Tween.LocalPosition(rm.transform,
                new(rm.transform.localPosition + (moveDir * Vector3.Scale(_map.roomSize.ToVector3(), moveDir).magnitude),
                    duration));
        }

        yield return new WaitForSeconds(duration);
    }
}
