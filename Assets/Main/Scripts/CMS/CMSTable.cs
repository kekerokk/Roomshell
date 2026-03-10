using System.Collections.Generic;
public class CMSTable<T> where T : CMSEntity, new() {
    List<T> list = new List<T>();
    Dictionary<string, T> dict = new Dictionary<string, T>();

    public void Add(T inst) {
        if (inst.id == null)
            inst.id = E.Id(inst.GetType());
        this.list.Add(inst);
        this.dict.Add(inst.id, inst);
    }

    public T New(string id) {
        T obj = new T();
        obj.id = id;
        this.list.Add(obj);
        this.dict.Add(id, obj);
        return obj;
    }

    public List<T> GetAll() => this.list;

    public T FindById(string id) {
        return CollectionExtensions.GetValueOrDefault<string, T>((IReadOnlyDictionary<string, T>)this.dict, id);
    }

    public T2 FindByType<T2>() where T2 : T {
        foreach (T obj in this.list) {
            if (obj is T2 byType)
                return byType;
        }
        return default(T2);
    }
}
