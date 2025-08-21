using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        try
        {
            var connStr = "server=192.168.0.170;user=olt;password=88889999;database=fgo_base;";
            using var conn = new MySqlConnection(connStr);
            conn.Open();
            return Ok("✅ 成功連線 MySQL");
        }
        catch (System.Exception ex)
        {
            return StatusCode(500, $"❌ 連線失敗: {ex.Message}");
        }
    }
}