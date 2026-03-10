
using System.Collections.Generic;
using UnityEngine;
using Zenject;
public interface IOnRoomCreated {
    public void OnRoomCreate(Room room);
}

public class AddMoveModifier : Interaction, IOnRoomCreated {
    [Inject] Map _map;

    public void OnRoomCreate(Room room) {
        if(!room.model.Is<TagAddMoveModifier>()) return;

        List<Vector2Int> availableSides = new(4);
        Vector2Int mid = room.coord;
        Vector2Int size = _map.size.Minus(1);

        if (mid.x > 0) availableSides.Add(mid.MinusX(1));
        if (mid.x < size.x) availableSides.Add(mid.PlusX(1));
        if (mid.y > 0) availableSides.Add(mid.MinusY(1));
        if (mid.y < size.x) availableSides.Add(mid.PlusY(1));

        Vector2Int randomSideDir = availableSides[Random.Range(0, availableSides.Count)] - mid;

        Vector3 dir1 = Quaternion.AngleAxis(90f, Vector3.forward) * randomSideDir.ToVector3();
        Vector3 dir2 = Quaternion.AngleAxis(-90f, Vector3.forward) * randomSideDir.ToVector3();

        // Debug.Log($"Original: {randomSideDir} ;Dir1: {dir1}, Dir2: {dir2}");
        // Debug.Log($"OriginalVec2Ints: {randomSideDir} ;Dir1: {dir1.ToVector2Int()}, Dir2: {dir2.ToVector2Int()}");

        room.modifiers.Add(new TagMoveRoomsByDir() {
            sideDirection = randomSideDir,
            moveDirection = (Random.Range(0, 2) == 0 ? dir1 : dir2).ToVector2Int()
        });
    }
}

