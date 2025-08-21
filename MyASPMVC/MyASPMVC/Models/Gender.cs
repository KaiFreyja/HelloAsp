using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyASPMVC.Models
{
    [Table("fgo_gender")]
    public class Gender : BaseModel
    {
        [Key]
        public int gid { set; get; }
    }
}
