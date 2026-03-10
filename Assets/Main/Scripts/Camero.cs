using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class Camero : MonoBehaviour {
    [SerializeField] Camera _camera;
    
    [Header("Params")]
    [SerializeField] Vector2Int _zoomRange;
    [SerializeField] float _zoomSpeed = 1f;
    [SerializeField] float _zoomSmooth = 0.4f;
    [SerializeField] float _cameraFollowSmooth = 1f;

    float _targetZoom = 0, _zoomVelocity;
    Vector3 _camVelocity;
    
    [Inject] Player _player;

    void Awake() {
        _targetZoom = _camera.orthographicSize;
    }

    void Update() {
        Vector2 scrollDelta = -Mouse.current.scroll.ReadValue();
        _targetZoom = Mathf.Clamp(_targetZoom += scrollDelta.y * Time.deltaTime * _zoomSpeed, _zoomRange.x, _zoomRange.y);
        _camera.orthographicSize = Mathf.SmoothDamp(_camera.orthographicSize, _targetZoom, ref _zoomVelocity, _zoomSmooth);

        // Vector3 camCenterWorld = _camera.ScreenToWorldPoint(new(Screen.width / 2f, Screen.width / 2f)).WithZ(_camera.transform.position.z);
        Vector3 playerPos = _player.transform.position.WithZ(_camera.transform.position.z);
        _camera.transform.position = Vector3.SmoothDamp(_camera.transform.position,
            playerPos, ref _camVelocity, _cameraFollowSmooth);
    }
}
