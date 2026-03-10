using UnityEngine;

public static class Vector3Extensions {
    public static Vector3Int[] ToVector3Int(this Vector3[] vec) {
        Vector3Int[] array = new Vector3Int[vec.Length];

        for (int i = 0; i < vec.Length; i++) {
            array[i] = new Vector3Int((int)vec[i].x, (int)vec[i].y);
        }

        return array;
    }
    public static Vector2Int ToVector2Int(this Vector3 vec) => new(Mathf.RoundToInt(vec.x), Mathf.RoundToInt(vec.y));
    public static Vector2[] ToVector2(this Vector3[] vec) {
        Vector2[] array = new Vector2[vec.Length];

        for (int i = 0; i < vec.Length; i++) {
            array[i] = new((int)vec[i].x, (int)vec[i].y);
        }

        return array;
    }
    public static Vector3 GetCenter(this Vector3[] array) {
        float left = float.MaxValue, right = float.MinValue, 
            up = float.MinValue, down = float.MaxValue,
            forward = float.MinValue, back = float.MaxValue;

        foreach (Vector3 vec in array) {
            if (vec.x < left) left = vec.x;
            if (vec.x > right) right = vec.x;
            if (vec.y < down) down = vec.y;
            if (vec.y > up) up = vec.y;
            if (vec.z < back) back = vec.z;
            if (vec.z > forward) forward = vec.z;
        }

        return Vector3.Lerp(new Vector3(left, down, back), new Vector3(right, up, forward), 0.5f);
    }  
    public static Vector3 GetSize(this Vector3[] array) {
        float left = float.MaxValue, right = float.MinValue, 
            up = float.MinValue, down = float.MaxValue,
            forward = float.MinValue, back = float.MaxValue;

        foreach (Vector3 vec in array) {
            if (vec.x < left) left = vec.x;
            if (vec.x > right) right = vec.x;
            if (vec.y < down) down = vec.y;
            if (vec.y > up) up = vec.y;
            if (vec.z < back) back = vec.z;
            if (vec.z > forward) forward = vec.z;
        }

        return new Vector3(right - left, up - down, forward - back);
    }
    public static Vector3 WithZ(this Vector3 vec, float z) {
        vec.z = z;
        return vec;
    }
}

public static class Vector2IntExtensions {
    public static Vector2Int MinusX(this Vector2Int vec, int val) => new(vec.x - val, vec.y);
    public static Vector2Int PlusX(this Vector2Int vec, int val) => new(vec.x + val, vec.y);
    public static Vector2Int MinusY(this Vector2Int vec, int val) => new(vec.x, vec.y - val);
    public static Vector2Int PlusY(this Vector2Int vec, int val) => new(vec.x, vec.y + val);
    public static Vector2Int Minus(this Vector2Int vec, int val) => new(vec.x - val, vec.y - val);
    public static Vector2 Minus(this Vector2Int vec, float val) => new(vec.x - val, vec.y - val);

    public static Vector3 ToVector3(this Vector2Int vec) => new Vector3(vec.x, vec.y);
}

public static class Vector2Extensions {
    public static Vector2 Minus(this Vector2 vec, int val) => new(vec.x - val, vec.y - val);
}

public static class Vector3Utils {
    public static Vector3[] Combine(Vector3[] one, Vector3[] two) {
        Vector3[] array = new Vector3[one.Length + two.Length];
        int id = 0;
        foreach (Vector3 vec in one) {
            array[id++] = vec;
        }
        foreach (Vector3 vec in two) {
            array[id++] = vec;
        }

        return array;
    }
}
