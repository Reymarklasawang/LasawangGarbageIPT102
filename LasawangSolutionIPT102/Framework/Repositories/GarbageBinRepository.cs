using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Data;

namespace Framework.Repositories
{
    public class GarbageBinRepository : IGarbageBinRepository
    {
        private readonly AppDbContext _context;

        public GarbageBinRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<GarbageBin> GetAll()
        {
            const string procName = "dbo.GetAllGarbageBin";

            var check = CheckStoredProcedure(procName);
            if (check.Exists)
            {
                using var connection = _context.CreateConnection();
                return connection.Query<GarbageBin>(
                    procName,
                    commandType: CommandType.StoredProcedure);
            }

            // Fallback: stored procedure missing — execute equivalent SELECT so the app continues working.
            using var conn = _context.CreateConnection();
            const string sql = @"SELECT BinId, BinName, Location, FillLevel, Status, LastCollected
                       FROM dbo.GarbageBin
                       ORDER BY BinId DESC;";
            return conn.Query<GarbageBin>(sql, commandType: CommandType.Text);
        }

        public IEnumerable<GarbageBin> Search(string keyword)
        {
            using var con = _context.CreateConnection();

            return con.Query<GarbageBin>(
                "SearchGarbageBin",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(GarbageBin bin)
        {
            using var con = _context.CreateConnection();

            // Pass only the parameters expected by the stored procedure.
            con.Execute("AddGarbageBin",
                new
                {
                    BinName = bin.BinName,
                    Location = bin.Location,
                    FillLevel = bin.FillLevel,
                    Status = bin.Status,
                    LastCollected = bin.LastCollected
                },
                commandType: CommandType.StoredProcedure);
        }

        public void Update(GarbageBin bin)
        {
            using var con = _context.CreateConnection();

            con.Execute("UpdateGarbageBin", bin,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(int id)
        {
            using var con = _context.CreateConnection();

            con.Execute("DeleteGarbageBin",
                new { BinId = id },
                commandType: CommandType.StoredProcedure);
        }

        /// <summary>
        /// Diagnostic: checks whether a stored procedure exists in the connected database and returns DB name and OBJECT_ID.
        /// Call this from startup or a debug button to confirm the runtime database and proc visibility.
        /// </summary>
        public (bool Exists, string Database, int? ObjectId) CheckStoredProcedure(string procName)
        {
            using var con = _context.CreateConnection();
            con.Open();

            // DB name
            var dbName = con.QueryFirstOrDefault<string>("SELECT DB_NAME()");

            // OBJECT_ID returns NULL when not found, numeric id when found
            var objId = con.QueryFirstOrDefault<int?>("SELECT OBJECT_ID(@name, 'P')", new { name = procName });

            // Treat 0 as not found as well (defensive)
            var exists = objId.HasValue && objId.Value != 0;

            return (exists, dbName, exists ? objId : null);
        }
    }
}