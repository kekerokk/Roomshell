using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
public static class ReflectionUtils {
    /// <summary>
    ///     Получает все типы из всех загруженных сборок, реализующие указанный интерфейс
    /// </summary>
    public static List<Type> GetAllTypesImplementing<T>() {
        Type interfaceType = typeof(T);
        var allTypes = new List<Type>();

        // Проходим по всем загруженным сборкам
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies()) {
            try {
                var types = assembly.GetTypes()
                    .Where(type => !type.IsAbstract &&
                        !type.IsInterface &&
                        interfaceType.IsAssignableFrom(type)
                    );

                allTypes.AddRange(types);
            }
            catch (ReflectionTypeLoadException ex) {
                // Некоторые сборки могут содержать типы, которые не удается загрузить
                Debug.LogWarning($"Не удалось загрузить некоторые типы из сборки {assembly.FullName}: {ex.Message}");
            }
        }

        return allTypes;
    }
    public static Type[] FindAllSubclasses<T>() {
        Type baseType = typeof(T);
        return Assembly.GetAssembly(baseType).GetTypes()
            .Where(type => type.IsSubclassOf(baseType) && !type.IsAbstract).ToArray();
    }

    /// <summary>
    ///     Проверяет, имеет ли тип конструктор без параметров
    /// </summary>
    public static bool HasParameterlessConstructor(Type type) => type.GetConstructor(Type.EmptyTypes) != null;
}
