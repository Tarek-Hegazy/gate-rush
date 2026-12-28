using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using GateRush.Data;

namespace GateRush.Content
{
    /// <summary>
    /// Content layer: levels and tuning live outside the build. On start the splash asks the
    /// remote manifest for a newer content version, caches it locally, and the game keeps
    /// playing from the last cached copy when there is no connection.
    /// </summary>
    public sealed class ContentService
    {
        public const string RemoteManifestUrl = "";
        public const string RemoteTuningUrl = "";

        public TuningData Tuning { get; private set; }
        public int CachedVersion { get; private set; }
        public string Status { get; private set; }
        public bool UpdateAvailable { get; private set; }

        private readonly string _cacheDir;
        private readonly string _cacheFile;

        public ContentService()
        {
            _cacheDir = Path.Combine(Application.persistentDataPath, "content");
            _cacheFile = Path.Combine(_cacheDir, "tuning.json");
            Tuning = new TuningData();
            Status = "bundled";
            LoadCache();
        }

        private void LoadCache()
        {
            try
            {
                if (!File.Exists(_cacheFile)) return;
                string json = File.ReadAllText(_cacheFile);
                var data = JsonUtility.FromJson<TuningData>(json);
                if (data != null && data.contentVersion > 0)
                {
                    Tuning = data;
                    CachedVersion = data.contentVersion;
                    Status = "cached v" + data.contentVersion;
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning("[GateRush] content cache unreadable: " + e.Message);
            }
        }

        /// <summary>Never throws and never blocks longer than the timeout: offline play always works.</summary>
        public IEnumerator CheckForUpdates(Action<string> onStatus, float timeoutSeconds)
        {
            if (string.IsNullOrEmpty(RemoteManifestUrl))
            {
                Status = string.IsNullOrEmpty(Status) ? "bundled" : Status;
                if (onStatus != null) onStatus(Status);
                yield break;
            }

            TuningData remote = null;
            yield return Fetch(RemoteTuningUrl, timeoutSeconds, data => remote = data);

            if (remote == null)
            {
                Status = "offline, using " + (CachedVersion > 0 ? "cached v" + CachedVersion : "bundled");
                if (onStatus != null) onStatus(Status);
                yield break;
            }

            if (remote.contentVersion > Tuning.contentVersion)
            {
                Tuning = remote;
                UpdateAvailable = true;
                try
                {
                    Directory.CreateDirectory(_cacheDir);
                    File.WriteAllText(_cacheFile, JsonUtility.ToJson(remote));
                    CachedVersion = remote.contentVersion;
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[GateRush] could not cache content: " + e.Message);
                }
                Status = "updated to v" + remote.contentVersion;
            }
            else
            {
                Status = "up to date v" + Tuning.contentVersion;
            }

            if (onStatus != null) onStatus(Status);
        }

        private IEnumerator Fetch(string url, float timeout, Action<TuningData> onDone)
        {
            using (UnityWebRequest req = UnityWebRequest.Get(url))
            {
                req.timeout = Mathf.Max(1, Mathf.RoundToInt(timeout));
                yield return req.SendWebRequest();

                if (req.result != UnityWebRequest.Result.Success)
                {
                    Debug.Log("[GateRush] content fetch failed: " + req.error);
                    yield break;
                }

                TuningData parsed = null;
                try
                {
                    parsed = JsonUtility.FromJson<TuningData>(req.downloadHandler.text);
                }
                catch (Exception e)
                {
                    Debug.LogWarning("[GateRush] content parse failed: " + e.Message);
                }

                if (parsed != null && parsed.contentVersion > 0) onDone(parsed);
            }
        }
    }
}
