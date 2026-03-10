using UnityEngine;
public class TagAddMoveModifier : EntityComponentDefinition{}
public class TagMoveRoomsByDir : EntityComponentDefinition, IAffectDirectionDescription,IAffectDescription {
    public Vector2Int moveDirection;
    public Vector2Int sideDirection;
    
    public Vector2Int side => sideDirection;
    public Vector2Int direction => moveDirection;

    public Sprite icon => Resources.Load<Sprite>("Signs/Moving");
}
