using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
//using MySql.Data.MySqlClient;


[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        /*
        var connStr = "server=192.168.0.170;user=olt;password=888899999;database=fgo_base;";
        using var conn = new MySqlConnection(connStr);
        conn.Open();
        Console.WriteLine("✅ Connected!");
        */

        /*
        JObject json = new JObject();
        json["id"] = 1;
        json["name"] = 2222;
        
        return Ok(json.ToString());
        */
        return Ok("Hello, ASP.NET Core!");
    }
}