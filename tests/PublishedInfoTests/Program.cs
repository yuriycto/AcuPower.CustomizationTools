using System;
using System.Collections.Generic;
using AcuPower.CustomizationTools.Models;
using Newtonsoft.Json;

namespace AcuPower.CustomizationTools.Tests
{
    /// <summary>
    /// GetPublished deserializes the real /CustomizationApi/GetPublished body into PublishedInfo.
    /// The bodies below are the shape returned by 26.101.0225 and 26.200.0334 instances.
    /// </summary>
    internal static class Program
    {
        private static int _failed;
        private static int _passed;

        private static int Main()
        {
            Run("two published projects and their items", () =>
            {
                const string body =
                    "{\"projects\":[{\"name\":\"AcuPowerMcpConnector\"},{\"name\":\"McpActionsExposed\"}]," +
                    "\"items\":[{\"key\":\"Code#APInvoiceEntryPayAndSaveExt.cs\",\"type\":\"Graph\"}," +
                    "{\"key\":\"EntityEndpoint#25.200.001§McpActionsExposed\",\"type\":\"EntityEndpoint\"}," +
                    "{\"key\":\"File#Bin\\\\AcuPower.AcumaticaMcp.dll\",\"type\":\"File\"}]," +
                    "\"log\":[]}";
                PublishedInfo info = JsonConvert.DeserializeObject<PublishedInfo>(body);
                Equal(new[] { "AcuPowerMcpConnector", "McpActionsExposed" }, info.ProjectNames, "ProjectNames");
                Equal(3, info.Items.Count, "Items.Count");
                Equal("Code#APInvoiceEntryPayAndSaveExt.cs", info.Items[0].Key, "Items[0].Key");
                Equal("Graph", info.Items[0].Type, "Items[0].Type");
                Equal("EntityEndpoint#25.200.001§McpActionsExposed", info.Items[1].Key, "Items[1].Key");
                Equal(@"File#Bin\AcuPower.AcumaticaMcp.dll", info.Items[2].Key, "Items[2].Key");
            });

            Run("one published project", () =>
            {
                PublishedInfo info = JsonConvert.DeserializeObject<PublishedInfo>(
                    "{\"projects\":[{\"name\":\"AcuPowerMcpConnector\"}],\"items\":[]}");
                Equal(new[] { "AcuPowerMcpConnector" }, info.ProjectNames, "ProjectNames");
            });

            Run("nothing published gives an empty array, not null", () =>
            {
                Equal(new string[0], JsonConvert.DeserializeObject<PublishedInfo>("{\"projects\":[],\"items\":[]}").ProjectNames, "empty list");
                Equal(new string[0], JsonConvert.DeserializeObject<PublishedInfo>("{}").ProjectNames, "no projects key");
                Equal(new string[0], JsonConvert.DeserializeObject<PublishedInfo>("{\"projects\":null}").ProjectNames, "null projects");
            });

            Run("null entries and blank names are skipped", () =>
            {
                PublishedInfo info = JsonConvert.DeserializeObject<PublishedInfo>(
                    "{\"projects\":[null,{\"name\":\"\"},{},{\"name\":\"A\"}]}");
                Equal(new[] { "A" }, info.ProjectNames, "ProjectNames");
            });

            Run("log entries still deserialize", () =>
            {
                PublishedInfo info = JsonConvert.DeserializeObject<PublishedInfo>(
                    "{\"projects\":[],\"log\":[{\"timestamp\":\"2026-10-19T22:20:39\",\"logType\":\"information\",\"message\":\"Done\"}]}");
                Equal(1, info.Log.Count, "Log.Count");
                Equal("Done", info.Log[0].Message, "Log[0].Message");
            });

            Run("ProjectNames is derived, not serialized", () =>
            {
                var info = new PublishedInfo { Projects = new List<PublishedProject> { new PublishedProject { Name = "A" } } };
                string json = JsonConvert.SerializeObject(info);
                Check(json.IndexOf("ProjectNames", StringComparison.Ordinal) < 0, "serialized JSON has no ProjectNames: " + json);
            });

            Console.WriteLine();
            Console.WriteLine(_passed + " passed, " + _failed + " failed");
            return _failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine("  PASS  " + name);
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine("  FAIL  " + name + ": " + ex.Message);
            }
        }

        private static void Check(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void Equal<T>(T expected, T actual, string what)
        {
            Check(EqualityComparer<T>.Default.Equals(expected, actual), what + ": expected <" + expected + ">, got <" + actual + ">");
        }

        private static void Equal(string[] expected, string[] actual, string what)
        {
            Check(actual != null, what + ": got null");
            string e = string.Join(", ", expected), a = string.Join(", ", actual);
            Check(e == a && expected.Length == actual.Length, what + ": expected [" + e + "], got [" + a + "]");
        }
    }
}
