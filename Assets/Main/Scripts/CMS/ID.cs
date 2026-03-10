internal static class ID<T> {
    static string cache;

    public static string Get()
    {
        if (ID<T>.cache == null)
            ID<T>.cache = typeof (T).FullName;
        return ID<T>.cache;
    }
}
