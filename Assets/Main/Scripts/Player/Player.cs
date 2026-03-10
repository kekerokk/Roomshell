using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {
    [SerializeField] CoreSeeker _coreSeeker;
    [SerializeField] PlayerMovement _movement;
    [SerializeField] DistanceJoint2D _coreJoint;

    MainInputs _inputs;
    InputAction _coreInteract;

    public PlayerMovement movement => _movement;

    public bool withCore => _coreJoint.connectedBody;

    void Awake() {
        _inputs = new();
        _inputs.Enable();
        _coreInteract = _inputs.Player.InteractCore;
        _coreInteract.performed += InteractWithCore;
    }
    void OnDestroy() => _inputs.Dispose();
    void InteractWithCore(InputAction.CallbackContext callbackContext) {
        if (withCore) {
            _coreJoint.connectedBody.GetComponent<Collider2D>().enabled = true;
            _coreJoint.connectedBody = null;
            _coreJoint.enabled = false;
        } else if(_coreSeeker.core) {
            Core core = _coreSeeker.core;
            core.col.enabled = false;
            _coreJoint.connectedBody = core.rb;
            _coreJoint.enabled = true;
        }
    }

    public void SetMovementActive(bool value) => _movement.active = value;
}
