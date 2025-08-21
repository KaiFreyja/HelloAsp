using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using MyASPMVC.DB;
using MyASPMVC.Models;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace MyASPMVC.Controllers.APIs
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitTestController : BaseController
    {
        private readonly AppDbContext _context;
        public UnitTestController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("AA")]
        public IActionResult AA()
        {
            CreateDB("Game_"+DateTime.Now.Ticks+".db");
            return Ok(new {message = "成功" });
        }

        private void CreateDB(string dbName)
        {
            string connStr = "Data Source=" + dbName;
            using (var conn = new SqliteConnection(connStr))
            {
                conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    InsertEntities(cmd, _context.Roles.ToArray());
                    InsertEntities(cmd, _context.Professions.ToArray());
                    InsertEntities(cmd, _context.Genders.ToArray());
                }

                conn.Close();
            }
        }

        // 通用函式
        private void InsertEntities<T>(SqliteCommand cmd, T[] entities)
        {
            if (entities.Length == 0)
                return;

            // 建立 Table
            cmd.CommandText = CreateTableSql(entities[0]);
            cmd.ExecuteNonQuery();

            // 插入資料
            foreach (var entity in entities)
            {
                cmd.CommandText = InsertTableSql(entity);
                cmd.ExecuteNonQuery();
            }
        }

        private string CreateTableSql(object obj)
        {
            string sql = "";

            var type = obj.GetType();
            sql += "CREATE TABLE `" + type.Name + "`(";
            var fields = type.GetProperties();
            for (int i = 0; i < fields.Length; i++)
            {
                if (i != 0)
                {
                    sql += ",";
                }
                var a = fields[i];

                if (a.DeclaringType == typeof(string))
                {
                    sql += a.Name + " TEXT";
                }
                else if (a.PropertyType == typeof(int) || a.PropertyType == typeof(long))
                {
                    sql += a.Name + " INTEGER";
                }
                else if (a.PropertyType == typeof(float) || a.PropertyType == typeof(Double))
                {
                    sql += a.Name + " REAL";
                }
                else if (a.PropertyType == typeof(bool))
                {
                    sql += a.Name + " BLOB";
                }
                else
                {
                    sql += a.Name + " TEXT";
                }
            }
            sql += ")";
            return sql;
        }

        private string InsertTableSql(object obj)
        {
            string sql = "";

            //INSERT INTO fgo_role("name", "class") VALUES("jjjj", "Rider")            

            var type = obj.GetType();

            sql = "INSERT INTO `" + type.Name + "`(";

            var fields = type.GetProperties();
            List<string> vs = new List<string>();

            for (int i = 0; i < fields.Length;i++)
            {
                if (i != 0)
                {
                    sql += ",";
                }
                var a = fields[i];
                sql += "\""+a.Name+"\"";

                vs.Add(a.Name);
            }
            sql += ") VALUES(";

            for (int i = 0; i < vs.Count; i++)
            {
                var a = vs[i];
                var prop = type.GetProperty(a);
                var v = prop.GetValue(obj);

                if (i != 0)
                {
                    sql += ",";
                }

                if (v is string)
                {
                    sql += "\"" + v + "\"";
                }
                else if (v is DateTime dt)
                {
                    sql += "\"" + dt.ToString("yyyy-MM-dd HH:mm:ss") + "\"";
                }
                else
                {
                    sql += v;
                }
            }
            sql += ")";
            return sql;
        }
    }

}
