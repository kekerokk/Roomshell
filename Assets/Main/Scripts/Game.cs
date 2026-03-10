using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class Game : SerializedMonoBehaviour, IInitializable {
    [SerializeField, Inject] Map _map;
    [SerializeField, Inject] Player _player;

    [Inject] GameUI _gameUI;
    [Inject] Interactor _interactor;
    [SerializeField] bool _roomInProcess;
    [SerializeField] Room _lastRoom;

    Vector3 _spawnPos;
    MainInputs _inputs;
    InputAction _restart;

    public void Initialize() {
        _map.CreateNew();
        _player.SetMovementActive(true);
        _spawnPos = _player.transform.position;
        _map.OnPlayerEnterRoom += PlayerEnterRoom;
        // _map.OnPlayerExitRoom += PlayerExitRoom;

        InitRooms();
        _lastRoom = _map.rooms[Vector2Int.zero];

        _inputs = new();
        _inputs.Enable();
        _restart = _inputs.Player.Restart;
        _restart.performed += Restart;
    }
    void InitRooms() {
        foreach (var room in _map.rooms) {
            foreach (var ev in _interactor.GetAll<IOnRoomCreated>()) {
                ev.OnRoomCreate(room.Value);
            }
            room.Value.RefreshView();
        }
    }
    void Restart(InputAction.CallbackContext obj) {
        _map.CreateNew();
        InitRooms();
        _lastRoom = _map.rooms[Vector2Int.zero];
        _player.transform.position = _spawnPos;
        _player.movement.ResetMe();
        _gameUI.Hide();
    }
    void OnDestroy() {
        _map.OnPlayerEnterRoom -= PlayerEnterRoom;
    }
    void PlayerEnterRoom(Room room) {
        // Debug.Log(_lastRoom == room);
        if(_player.withCore == false || _roomInProcess || _lastRoom == room) return;

        StartCoroutine(ExitRoomProcess(_lastRoom));
        
        _lastRoom = room;

        Debug.Log($"Player Enter room {room.model.id}", room);
        StartCoroutine(EnterRoomProcess(room));
    }
    void PlayerExitRoom(Room room) {
        // if(_player.withCore == false || _roomInProcess || _lastRoom == room) return;
        // _lastRoom = room;

        Debug.Log($"Player Exit room {room.model.id}", room);
        StartCoroutine(ExitRoomProcess(room));
    }

    IEnumerator EnterRoomProcess(Room room) {
        _roomInProcess = true;
        room.CloseAllWalls();

        foreach (var evt in _interactor.GetAll<IOnEnterRoom>()) {
            yield return evt.OnEnter(room);
        }
        
        room.RestoreWalls();
        _roomInProcess = false;
    }
    IEnumerator ExitRoomProcess(Room room) {
        foreach (var evt in _interactor.GetAll<IOnExitRoom>()) {
            yield return evt.OnExit(room);
        }
    }
}
