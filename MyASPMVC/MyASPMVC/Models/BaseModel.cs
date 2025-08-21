using System.ComponentModel.DataAnnotations.Schema;

namespace MyASPMVC.Models
{
    public class BaseModel
    {
        public string name { set; get; }
        public string description { set; get; }

        public int seq { set; get; }
        [Column("switch")]
        public bool isOn { set; get; }
        public DateTime created_at { set; get; }
        public DateTime updated_at { set; get; }
    }
}
