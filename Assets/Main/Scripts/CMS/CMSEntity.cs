using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CMSEntity {
    public string id;
    [SerializeReference]
    public List<EntityComponentDefinition> components = new();
    
    public static implicit operator string(CMSEntity e) {
        return e.id;
    }
    
    public T Define<T>() where T : EntityComponentDefinition, new() {
        var obj1 = Get<T>();
        if (obj1 != null)
            return obj1;
        var obj2 = new T();
        components.Add(obj2);
        return obj2;
    }
    public T Define<T>(Action<T> action) where T : EntityComponentDefinition, new() {
        var obj1 = Get<T>();
        if (obj1 != null) {
            action(obj1);
            return obj1;
        }
        var obj2 = new T();
        components.Add(obj2);
        action(obj2);
        return obj2;
    }

    public bool Is<T>(out T unknown) where T : EntityComponentDefinition, new() {
        unknown = Get<T>();
        return unknown != null;
    }

    public bool Is<T>() where T : EntityComponentDefinition, new() => Get<T>() != null;
    public bool Is(Type type) => components.Find(m => m?.GetType() == type) != null;

    public T Get<T>() where T : EntityComponentDefinition, new() => components.Find(m => m is T) as T;
    
    public List<T> GetAll<T>() where T : EntityComponentDefinition, new() => 
        components.FindAll(m => m is T).ConvertAll(m => m as T);

    protected bool Equals(CMSEntity other) => id == other.id;
    public override bool Equals(object obj) {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj is CMSEntity entity && Equals(entity);
    }
    public override int GetHashCode() => id?.GetHashCode() ?? 0;
}
