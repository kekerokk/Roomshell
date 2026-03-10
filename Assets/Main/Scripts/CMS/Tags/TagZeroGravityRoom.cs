using System;
using UnityEngine;

[Serializable]
public class TagZeroGravityRoom : EntityComponentDefinition, IAffectDescription {
    public Sprite icon => Resources.Load<Sprite>("Signs/ZeroGrav");
}
