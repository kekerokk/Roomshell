using System;
using System.Collections.Generic;
using UnityEngine;

public class CMS {
    static CMSTable<CMSEntity> all = new();
    static bool isInit;

    public static void Init() {
        if (isInit)
            return;
        isInit = true;
        AutoAdd();
    }

    static void AutoAdd() {
        foreach (Type subclass in ReflectionUtils.FindAllSubclasses<CMSEntity>()) {
            // Debug.Log($"LOAD ENTITY {subclass}");
            var cmsEntity = Activator.CreateInstance(subclass) as CMSEntity;
            cmsEntity.id = subclass.ToString();
            all.Add(cmsEntity);
        }
        foreach (CMSEntityPfb cmsEntityPfb in Resources.LoadAll<CMSEntityPfb>(nameof(CMS))) {
            // Debug.Log("LOAD ENTITY " + cmsEntityPfb.GetId());
            all.Add(new CMSEntity() {
                    id = cmsEntityPfb.GetId(),
                    components = new(cmsEntityPfb.Components)
                }
            );
        }
    }

    public static CMSEntity Get(string def_id = null) => string.IsNullOrEmpty(def_id) ? null : Get<CMSEntity>(def_id);

    public static T Get<T>(string def_id = null) where T : CMSEntity {
        if (def_id == null)
            def_id = E.Id<T>();
        if (all.FindById(def_id) is T byId)
            return byId;
        throw new("unable to resolve entity id '" + def_id + "'");
    }

    public static T GetData<T>(string def_id = null) where T : EntityComponentDefinition, new() => Get<CMSEntity>(def_id).Get<T>();

    public static List<T> GetAll<T>() where T : CMSEntity {
        var all = new List<T>();
        foreach (CMSEntity cmsEntity in CMS.all.GetAll()) {
            if (cmsEntity is T entity)
                all.Add(entity);
        }
        return all;
    }  
    public static List<CMSEntity> GetAllEntities<T>() where T : CMSEntity {
        var all = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in CMS.all.GetAll()) {
            if (cmsEntity is T)
                all.Add(cmsEntity);
        }
        return all;
    }

    public static List<CMSEntity> GetAllWith<T>() where T : EntityComponentDefinition, new() {
        var allWith = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T>())
                allWith.Add(cmsEntity);
        }
        return allWith;
    }   
    public static void GetAllWith<T>(in List<CMSEntity> storage) where T : EntityComponentDefinition, new() {
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T>())
                storage.Add(cmsEntity);
        }
    }
    public static List<CMSEntity> GetAllWith<T, T2>() where T : EntityComponentDefinition, new() 
        where T2 : EntityComponentDefinition, new() {
        var allWith = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T>() && cmsEntity.Is<T2>())
                allWith.Add(cmsEntity);
        }
        return allWith;
    }

    public static List<CMSEntity> GetAllWithAny<T, T2>()
        where T : EntityComponentDefinition, new()
        where T2 : EntityComponentDefinition, new() {
        var allWithAny = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T>() || cmsEntity.Is<T2>())
                allWithAny.Add(cmsEntity);
        }
        return allWithAny;
    }

    public static List<CMSEntity> GetAllWithAny<T1, T2, T3>()
        where T1 : EntityComponentDefinition, new()
        where T2 : EntityComponentDefinition, new()
        where T3 : EntityComponentDefinition, new() {
        var allWithAny = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T1>() || cmsEntity.Is<T2>() || cmsEntity.Is<T3>())
                allWithAny.Add(cmsEntity);
        }
        return allWithAny;
    }

    public static List<CMSEntity> GetAllWithAny<T1, T2, T3, T4>()
        where T1 : EntityComponentDefinition, new()
        where T2 : EntityComponentDefinition, new()
        where T3 : EntityComponentDefinition, new()
        where T4 : EntityComponentDefinition, new() {
        var allWithAny = new List<CMSEntity>();
        foreach (CMSEntity cmsEntity in all.GetAll()) {
            if (cmsEntity.Is<T1>() || cmsEntity.Is<T2>() || cmsEntity.Is<T3>() || cmsEntity.Is<T4>())
                allWithAny.Add(cmsEntity);
        }
        return allWithAny;
    }

    public static void Unload() {
        isInit = false;
        all = new();
    }
}
