using System;
public static class E {
    public static string Id(Type getType) => getType.FullName;

    public static string Id<T>() => ID<T>.Get();
}
