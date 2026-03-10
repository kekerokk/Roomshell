using System;
using System.Collections.Generic;
// using Sirenix.OdinInspector;
using Unity.Collections;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public sealed class SubclassSelectorAttribute : PropertyAttribute
{
    public bool UseToStringAsLabel { get; set; }
}
public class CMSEntityPfb : MonoBehaviour {
    [ReadOnly]
    public string builtId;
    [SerializeReference, SubclassSelector]
    public List<EntityComponentDefinition> Components;

    public string GetId() => builtId;

    void OnValidate() {
        builtId = name;
    }

    public override string ToString() => GetId();

    public static implicit operator string(CMSEntityPfb input) => input.GetId();

    public CMSEntity AsEntity() => CMS.Get<CMSEntity>(GetId());

    public T As<T>() where T : EntityComponentDefinition, new() => AsEntity().Get<T>();
    public T Get<T>() where T : EntityComponentDefinition, new() => Components.Find(m => m is T) as T;
}
