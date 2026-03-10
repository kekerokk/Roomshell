using UnityEngine;
[CreateAssetMenu(fileName = "Room Config", menuName = "Scriptable Objects/Room config")]
public class RoomConstructConfig : ScriptableObject {
    [field: SerializeField] public Material RoomMat { get; private set; } 
    [field: SerializeField] public Material SideMat { get; private set; }
    [field: SerializeField] public Material DoorMat { get; private set; } 
    [field: SerializeField] public RoomView ViewPrefab { get; private set; } 
    
    [field: SerializeField] public Vector2Int size { get; private set; } = new(12, 12);
    [field: SerializeField] public float doorWidth { get; private set; } = 1f;
    [field: SerializeField] public float doorHeight { get; private set; } = 0.15f;
    [field: SerializeField] public float wallHeight { get; private set; } = 0.3f;
    [field: SerializeField] public float crossHeight { get; private set; } = 1f;
    [field: SerializeField] public float crossWidth { get; private set; } = 0.15f;
    [field: SerializeField] public LayerMask layerMask { get; private set; }
}
