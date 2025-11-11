using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace AI.Core
{
    /// <summary>
    /// 运行时黑板，使用简单的键值 API 存储 AI 决策变量。
    /// 数值按实例维护，并镜像到便于检视器调试的快照中。
    /// </summary>
    [CreateAssetMenu(fileName = "Blackboard", menuName = "AI/Blackboard")]
    public class Blackboard : ScriptableObject
    {
        private const string DefaultSnapshotLabel = "空";

        [Serializable]
        private enum ValueKind
        {
            Float,
            Int,
            Bool,
            String,
            Enum,
            Object
        }

        [Serializable]
        private class DefaultEntry
        {
            [SerializeField] private string key = string.Empty;
            [SerializeField] private ValueKind kind = ValueKind.Float;
            [SerializeField] private float floatValue;
            [SerializeField] private int intValue;
            [SerializeField] private bool boolValue;
            [SerializeField] private string stringValue = string.Empty;
            [SerializeField] private string enumType = string.Empty;
            [SerializeField] private string enumValue = string.Empty;
            [SerializeField] private UnityEngine.Object objectValue;

            public string Key => key;

            public object BuildValue()
            {
                switch (kind)
                {
                    case ValueKind.Float:
                        return floatValue;
                    case ValueKind.Int:
                        return intValue;
                    case ValueKind.Bool:
                        return boolValue;
                    case ValueKind.String:
                        return stringValue;
                    case ValueKind.Enum:
                        if (!string.IsNullOrWhiteSpace(enumType))
                        {
                            Type resolvedType = Type.GetType(enumType);
                            if (resolvedType != null && resolvedType.IsEnum)
                            {
                                try
                                {
                                    return Enum.Parse(resolvedType, enumValue, true);
                                }
                                catch
                                {
                                    // 忽略，继续执行字符串回退。
                                }
                            }
                        }
                        return enumValue;
                    case ValueKind.Object:
                        return objectValue;
                    default:
                        return null;
                }
            }
        }

        [Serializable]
        private struct DebugEntry
        {
            public string key;
            public string value;
            public string type;
        }

        [Header("默认值")]
        [SerializeField]
        private List<DefaultEntry> defaultValues = new List<DefaultEntry>();

        [Header("调试")]
        [SerializeField, TextArea]
        private string snapshot = DefaultSnapshotLabel;
        [SerializeField]
        private List<DebugEntry> debugEntries = new List<DebugEntry>();

        [NonSerialized]
        private readonly Dictionary<string, object> runtimeValues = new Dictionary<string, object>();
        [NonSerialized]
        private bool isInitialized;

        /// <summary>
        /// 创建一个包含默认值拷贝的运行时黑板副本。
        /// </summary>
        public Blackboard CreateRuntimeClone()
        {
            Blackboard clone = Instantiate(this);
            clone.hideFlags = HideFlags.HideAndDontSave;
            clone.InitializeDefaults();
            return clone;
        }

        /// <summary>
        /// 清空运行时数值并恢复默认设置。
        /// </summary>
        public void ResetRuntime()
        {
            runtimeValues.Clear();
            isInitialized = false;
            InitializeDefaults();
        }

        /// <summary>
        /// 尝试读取与 <paramref name="key"/> 关联的值。
        /// 当键缺失或类型不匹配时返回 <paramref name="defaultValue"/>。
        /// </summary>
        public T Get<T>(string key, T defaultValue = default)
        {
            EnsureInitialized();

            if (runtimeValues.TryGetValue(key, out object value))
            {
                if (value is T typedValue)
                {
                    return typedValue;
                }

                try
                {
                    return (T)Convert.ChangeType(value, typeof(T));
                }
                catch
                {
                    // 忽略，继续执行默认处理。
                }
            }

            return defaultValue;
        }

        /// <summary>
        /// 设置或替换与 <paramref name="key"/> 对应的值。
        /// </summary>
        public void Set<T>(string key, T value)
        {
            EnsureInitialized();
            runtimeValues[key] = value;
            UpdateDebugEntry(key, value);
        }

        /// <summary>
        /// 当存在指定键的值时返回 true。
        /// </summary>
        public bool HasKey(string key)
        {
            EnsureInitialized();
            return runtimeValues.ContainsKey(key);
        }

        private void EnsureInitialized()
        {
            if (isInitialized)
            {
                return;
            }

            InitializeDefaults();
        }

        private void InitializeDefaults()
        {
            runtimeValues.Clear();
            debugEntries.Clear();

            if (defaultValues != null)
            {
                foreach (DefaultEntry entry in defaultValues)
                {
                    if (string.IsNullOrWhiteSpace(entry.Key))
                    {
                        continue;
                    }

                    object value = entry.BuildValue();
                    runtimeValues[entry.Key] = value;
                    debugEntries.Add(new DebugEntry
                    {
                        key = entry.Key,
                        value = FormatValue(value),
                        type = value != null ? value.GetType().Name : "null"
                    });
                }
            }

            isInitialized = true;
            RefreshSnapshot();
        }

        private void UpdateDebugEntry(string key, object value)
        {
            string formatted = FormatValue(value);
            string typeName = value != null ? value.GetType().Name : "null";

            bool updated = false;
            for (int i = 0; i < debugEntries.Count; i++)
            {
                if (debugEntries[i].key != key)
                {
                    continue;
                }

                debugEntries[i] = new DebugEntry
                {
                    key = key,
                    value = formatted,
                    type = typeName
                };
                updated = true;
                break;
            }

            if (!updated)
            {
                debugEntries.Add(new DebugEntry
                {
                    key = key,
                    value = formatted,
                    type = typeName
                });
            }

            RefreshSnapshot();
        }

        private void RefreshSnapshot()
        {
            if (runtimeValues.Count == 0)
            {
                snapshot = DefaultSnapshotLabel;
                return;
            }

            var builder = new StringBuilder();
            debugEntries.Sort((a, b) => string.CompareOrdinal(a.key, b.key));
            foreach (DebugEntry entry in debugEntries)
            {
                builder.Append(entry.key);
                builder.Append(" = ");
                builder.Append(entry.value);
                builder.Append(" (");
                builder.Append(entry.type);
                builder.AppendLine(")");
            }

            snapshot = builder.ToString();
        }

        private static string FormatValue(object value)
        {
            return value switch
            {
                null => "null",
                float f => f.ToString("0.###"),
                double d => d.ToString("0.###"),
                Vector2 v2 => $"({v2.x:0.###}, {v2.y:0.###})",
                Vector3 v3 => $"({v3.x:0.###}, {v3.y:0.###}, {v3.z:0.###})",
                _ => value.ToString()
            };
        }
    }
}
