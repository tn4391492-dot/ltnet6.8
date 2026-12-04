using System;
using System.Configuration;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public static class DBConnection
    {
        private static string? _resolvedConnStr;
        private static bool _dbInitialized;
        private static readonly object _syncLock = new object();

        private static readonly string[] CandidateServers = new[]
        {
            @"np:\\.\pipe\MSSQL$QUYEN\sql\query",
            @"localhost\QUYEN",
            @".\QUYEN",
            @"np:\\.\pipe\MSSQL$SQLEXPRESS\sql\query",
            @"localhost\SQLEXPRESS",
            @".\SQLEXPRESS",
            @"localhost"
        };

        public static SqlConnection GetConnection()
        {
            EnsureDatabaseReady();
            return new SqlConnection(_resolvedConnStr);
        }

        private static void EnsureDatabaseReady()
        {
            lock (_syncLock)
            {
                if (_dbInitialized && !string.IsNullOrEmpty(_resolvedConnStr)) return;

                var configSetting = ConfigurationManager.ConnectionStrings["BilliardsDB"];
                if (configSetting != null && !string.IsNullOrWhiteSpace(configSetting.ConnectionString))
                {
                    try
                    {
                        var csb = new SqlConnectionStringBuilder(configSetting.ConnectionString);
                        string cfgServer = csb.DataSource;
                        if (TryInitializeOnServer(cfgServer))
                        {
                            _resolvedConnStr = configSetting.ConnectionString;
                            _dbInitialized = true;
                            return;
                        }
                    }
                    catch { }
                }

                string? workingServer = null;
                foreach (var srv in CandidateServers)
                {
                    if (TryInitializeOnServer(srv))
                    {
                        workingServer = srv;
                        break;
                    }
                }

                if (workingServer == null)
                {
                    _resolvedConnStr = configSetting?.ConnectionString
                        ?? @"Data Source=localhost\QUYEN;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;";
                    return;
                }

                _resolvedConnStr = $"Data Source={workingServer};Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;";
                _dbInitialized = true;
            }
        }

        private static bool TryInitializeOnServer(string serverName)
        {
            if (string.IsNullOrWhiteSpace(serverName)) return false;

            string masterConn = $"Data Source={serverName};Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;";
            try
            {
                using var conn = new SqlConnection(masterConn);
                conn.Open();

                using var cmdCheck = new SqlCommand(
                    "SELECT CASE WHEN DB_ID('BilliardsDB') IS NOT NULL AND OBJECT_ID('BilliardsDB.dbo.BanBida', 'U') IS NOT NULL THEN 1 ELSE 0 END",
                    conn);
                int ready = Convert.ToInt32(cmdCheck.ExecuteScalar());
                if (ready == 0)
                {
                    RunScriptFile(conn);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void RunScriptFile(SqlConnection conn)
        {
            string? scriptPath = FindScriptPath();
            if (scriptPath == null || !File.Exists(scriptPath)) return;

            string script = File.ReadAllText(scriptPath);
            var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (var batch in batches)
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                using var cmd = new SqlCommand(batch, conn);
                cmd.ExecuteNonQuery();
            }
        }

        private static string? FindScriptPath()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            for (int i = 0; i < 8; i++)
            {
                string candidate = Path.Combine(dir, "Database", "ScriptDB.sql");
                if (File.Exists(candidate)) return candidate;
                var parent = Directory.GetParent(dir);
                if (parent == null) break;
                dir = parent.FullName;
            }
            return null;
        }
    }
}
