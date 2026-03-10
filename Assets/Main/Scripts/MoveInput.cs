using System;
using UnityEngine;
using UnityEngine.InputSystem;

public abstract class MoveInput : IDisposable {
    public abstract Vector2 GetMove();
    public abstract bool IsJump();
    public abstract void Dispose();
}

[Serializable]
public class DefaultMovement : MoveInput {
    MainInputs _inputs;
    InputAction _move, _jump;

    public DefaultMovement() {
        
        _inputs = new MainInputs();
        _inputs.Enable();
        _move = _inputs.Player.Move;
        _jump = _inputs.Player.Jump;
    }

    public override Vector2 GetMove() => _move.ReadValue<Vector2>();
    public override bool IsJump() => _jump.WasPerformedThisFrame(); 

    public override void Dispose() => _inputs.Dispose();
}
public class DrunkMovement : MoveInput {
    // todo change 'WASD' keys to random
    
    public override Vector2 GetMove() {
        throw new NotImplementedException();
    }
    public override bool IsJump() {
        throw new NotImplementedException();
    }
    public override void Dispose() {
        throw new NotImplementedException();
    }
}
