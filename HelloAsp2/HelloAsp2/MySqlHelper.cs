using MySqlConnector;
using Newtonsoft.Json.Linq;
using System.Data;

namespace HelloAsp2
{
    public class MySqlHelper
    {
        private string dbName = "";
        MySqlConnection cnn = null;
        public MySqlHelper(string dbName)
        {
            this.dbName = dbName;
        }

        public void OpenDB()
        {
            var connStr = "server=" + ConfigDB.DB_IP + ";user=" + ConfigDB.DB_USER + ";password=" + ConfigDB.DB_PASSWORD + ";database=" + dbName + ";";
            cnn = new MySqlConnection(connStr);
            cnn.Open();

        }

        public void CloseDB()
        {
            if (cnn != null)
            {
                cnn.Close();
            }
        }

        public JArray ExecuteSQL(string sql)
        {
            if (cnn == null) OpenDB(); // 自動開啟

            var result = new JArray();
            using (var cmd = cnn.CreateCommand())
            {
                cmd.CommandText = sql;

                using (IDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        JObject row = new JObject();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row[reader.GetName(i)] = reader.IsDBNull(i)
                            ? JValue.CreateNull()
                            : JToken.FromObject(reader.GetValue(i));
                        }
                        result.Add(row);
                    }
                }
            }
            return result;
        }

    }
}
