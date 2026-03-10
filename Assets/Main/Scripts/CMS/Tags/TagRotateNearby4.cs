using UnityEngine;
public class TagRotateNearby4 : EntityComponentDefinition, IAffectDescription {

    public Sprite icon => Resources.Load<Sprite>("Signs/Rolling");
}
