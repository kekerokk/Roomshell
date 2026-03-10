using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

public abstract class Interaction {
    public virtual int Priority() => global::Priority.NORMAL;
}

public static class Priority {
    public const int FIRST = 0;
    public const int NORMAL = 1000;
    public const int LATEST = 2000;
    public const int LATEST_CRITICAL = 2001;
}

public class Interactor {
    public List<Interaction> all = new();
    bool initialized;

    [Inject]
    public void Init(DiContainer container) {
        if(initialized) return;
        
        Debug.Log($"Interactor Initialization");
        var allTypes = ReflectionUtils.GetAllTypesImplementing<Interaction>();
        foreach (Type type in allTypes) {
            var inst = Activator.CreateInstance(type) as Interaction;
            all.Add(inst);
            container.Inject(inst);
        }
        initialized = true;
    }

    public List<T> FindAll<T>() { 
        return InteractionCache<T>.FindAll(this);
    }
    public List<T> GetAll<T>() => FindAll<T>();
}

public static class InteractionCache<T> {
    static List<T> all;

    public static List<T> FindAll(Interactor interactor) {
        if (all != null) 
            return all;
        
        all = new List<T>(64);
        foreach (Interaction interaction in interactor.all) {
            if (interaction is T ast)
                all.Add(ast);
        }
        all.Sort((a, b) => (a as Interaction).Priority() - (b as Interaction).Priority());

        return all;
    }
}

