using System.Collections;
using PrimeTween;
using UnityEngine;
using Zenject;
public class RotateNearby : Interaction, IOnEnterRoom {
    [Inject] Map _map; // Mistake
    
    float duration = 2f;
    WaitForSeconds wait;

    public RotateNearby() => wait = new(duration);
    
    public IEnumerator OnEnter(Room room) {
        if(!room.model.Is<TagRotateNearby4>() && !room.model.Is<TagRotateNearby9>()) yield break;

        var rooms = room.model.Is<TagRotateNearby4>() ? _map.GetNearby4(room.coord) : _map.GetNearby8(room.coord);
        // foreach (Room room1 in rooms) {
        //     Debug.Log(room1, room1);
        // }

        foreach (Room rm in rooms) {
            Tween.Rotation(rm.transform,
                new TweenSettings<Quaternion>(Quaternion.LookRotation(Vector3.forward, Quaternion.AngleAxis(90f, Vector3.forward) * rm.transform.up), duration, Ease.InOutBack));
        }

        yield return wait;
    }
}
