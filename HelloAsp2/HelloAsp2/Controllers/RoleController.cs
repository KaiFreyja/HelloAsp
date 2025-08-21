using HelloAsp2;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

[ApiController]
[Route("api/[controller]")]
public class RoleController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        try
        {
            
            MySqlHelper helper = new MySqlHelper(ConfigDB.DB_1);
            helper.OpenDB();
            string sql = "SELECT * FROM " + ConfigDB.DB_1 + "." + ConfigDB.TABLE_1_1;
            JArray record = helper.ExecuteSQL(sql);
            helper.CloseDB();

            JObject result = new JObject();
            result.Add("data", record);

            return Ok(result.ToString());
            
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, $"❌ 連線失敗: {ex.Message}");
        }
    }
}