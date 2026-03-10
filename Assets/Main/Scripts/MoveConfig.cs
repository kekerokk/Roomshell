using System;
using UnityEngine;

[Serializable]
public class MoveConfig {
    [field: SerializeField] public Vector3 gravity { get; protected set; }
    [field: SerializeField] public float speed { get; protected set; }
    [field: SerializeField] public float acceleration { get; protected set; }
    [field: SerializeField] public float jumpHeight { get; protected set; }
    [field: SerializeField] public float gravitySharpness { get; protected set; }

    public static MoveConfig @default => new MoveConfig() {
        gravity = Physics.gravity,
        gravitySharpness = 5f,
        speed = 7f,
        jumpHeight = 19f,
        acceleration = 30f,
    }; 
    public static MoveConfig ZeroGrav => new MoveConfig() {
        gravity = Physics.gravity * 0.2f,
        gravitySharpness = 5f,
        speed = 4f,
        jumpHeight = 12f,
        acceleration = 6f,
    };
}

public class CustomGravity : MoveConfig {
    public void Change(Vector3 value) => gravity = value;
}