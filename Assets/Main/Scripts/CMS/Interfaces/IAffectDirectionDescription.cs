using UnityEngine;

public interface IAffectDirectionDescription {
    public Vector2Int side { get; }
    public Vector2Int direction { get; }
}