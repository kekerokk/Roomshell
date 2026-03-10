using System;
using UnityEngine;

[Serializable]
public class TagRoomColor : EntityComponentDefinition {
    [field: SerializeField] public Color color { get; private set; }
}
