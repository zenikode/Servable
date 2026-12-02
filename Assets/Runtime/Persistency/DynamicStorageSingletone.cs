using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Servable.Runtime.ObservableProperty;
using UnityEngine;

namespace Servable.Runtime.Persistency
{
    public class DynamicStorageSingletone
    {
        public static readonly DynamicStorageSingletone Instance = new();

        public void Init(string filePathRelative)
        {
            FilePathRelative = filePathRelative;
            _cache = null;
            EnsureLoaded();
            SessionId = Guid.NewGuid();
            CmdReconnect.Emit(SessionId);
        }

        // Last session issued by Init. Kept so assets that are loaded later (referenced
        // only by the next scene) can restore their state on subscribe.
        public Guid SessionId { get; private set; } = Guid.Empty;

        public void AddListener(Action<Guid> listener)
        {
            CmdReconnect.AddListener(listener);
            // CmdReconnect is a one-shot command. ScriptableObjects referenced only by the
            // target scene are enabled after Init(), so without replay they keep defaults
            // (e.g. Progress == -1) on the first load and recover only on the next one.
            if (SessionId != Guid.Empty)
                listener?.Invoke(SessionId);
        }

        public void RemoveListener(Action<Guid> listener)
        {
            CmdReconnect.RemoveListener(listener);
        }

        private readonly object _sync = new();
        private Dictionary<string, JToken> _cache; 
        public string FilePathRelative { get; private set; }

        public ObservableCommand<Guid> CmdReconnect { get; } = new();

        private void EnsureLoaded()
        {
            if (string.IsNullOrEmpty(FilePathRelative))
                Debug.LogWarning("DynamicStorageSingletone needs to be initialized");
            
            lock (_sync)
            {
                if (_cache != null) return;
                var filePath = Path.Combine(Application.persistentDataPath, FilePathRelative) + ".json";
                if (File.Exists(filePath))
                {
                    var text = File.ReadAllText(filePath);
                    if (string.IsNullOrWhiteSpace(text))
                    {
                        _cache = new Dictionary<string, JToken>();
                        return;
                    }

                    try
                    {
                        var jo = JObject.Parse(text);
                        _cache = jo.Properties().ToDictionary(p => p.Name, p => p.Value);
                    }
                    catch
                    {
                        _cache = new Dictionary<string, JToken>();
                    }
                }
                else
                {
                    _cache = new Dictionary<string, JToken>();
                }
            }
        }

        public bool HasKey(string key)
        {
            EnsureLoaded();
            lock (_sync) return _cache.ContainsKey(key);
        }

        public T Get<T>(string key, T defaultValue = default)
        {
            EnsureLoaded();
            lock (_sync)
            {
                if (_cache.TryGetValue(key, out var token))
                {
                    try
                    {
                        var value = token.ToObject<T>();

                        return value;
                    }
                    catch
                    {
                        return defaultValue;
                    }
                }

                return defaultValue;
            }
        }

        public void Set<T>(string key, T value)
        {
            EnsureLoaded();
            lock (_sync)
            {
                _cache[key] = value == null ? JValue.CreateNull() : JToken.FromObject(value);
                SaveInternal();
            }
        }

        public void RemoveKey(string key)
        {
            EnsureLoaded();
            lock (_sync)
            {
                if (_cache.Remove(key)) SaveInternal();
            }
        }

        private void SaveInternal()
        {
            var jo = new JObject();
            foreach (var kv in _cache) jo[kv.Key] = kv.Value;
            try
            {
                var filePath = Path.Combine(Application.persistentDataPath, FilePathRelative) + ".json";
                var dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(filePath, jo.ToString(Formatting.Indented));
            }
            catch
            {
                Debug.LogError("Failed to save dynamic storage");
            }
        }
    }
}