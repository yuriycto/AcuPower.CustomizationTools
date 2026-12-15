using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace AcuPower.CustomizationTools.Models
{
    public class LogEntry
    {
        public string Timestamp;
        public string LogType;
        public string Message;
    }

    public class ImportResult
    {
        public List<LogEntry> Log;
        public bool IsError;
    }

    public class PublishEndResult
    {
        public bool IsCompleted;
        public bool IsFailed;
        public List<LogEntry> Log;
    }

    /// <summary>
    /// Response of /CustomizationApi/GetPublished:
    /// {"projects":[{"name":"..."}],"items":[{"key":"...","type":"..."}],"log":[...]}.
    /// </summary>
    public class PublishedInfo
    {
        public List<PublishedProject> Projects;
        public List<PublishedItem> Items;
        public List<LogEntry> Log;

        /// <summary>Names of the published projects; empty (never null) when none are published.</summary>
        [JsonIgnore]
        public string[] ProjectNames
        {
            get
            {
                if (Projects == null) return new string[0];
                return Projects
                    .Where(p => p != null && !string.IsNullOrEmpty(p.Name))
                    .Select(p => p.Name)
                    .ToArray();
            }
        }
    }

    public class PublishedProject
    {
        public string Name;
    }

    /// <summary>One merged item of the published set, e.g. Key "Code#MyGraph.cs", Type "Graph".</summary>
    public class PublishedItem
    {
        public string Key;
        public string Type;
    }

    public enum TenantMode
    {
        Current = 0,
        All = 1,
        List = 2
    }
}
