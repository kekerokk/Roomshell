using System;
using System.Collections.Generic;

public class ModifiersContainer {
    public List<EntityComponentDefinition> container = new();
    public bool Is<T>(out T unknown) where T : EntityComponentDefinition, new() {
        unknown = Get<T>();
        return unknown != null;
    }

    public bool Is<T>() where T : EntityComponentDefinition, new() => Get<T>() != null;
    public bool Is(Type type) => container.Find(m => m?.GetType() == type) != null;
    public T Get<T>() where T : EntityComponentDefinition, new() => container.Find(m => m is T) as T;
    public void Add<T>(T inst) where T : EntityComponentDefinition, new() => container.Add(inst);
}
