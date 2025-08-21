using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyASPMVC.Models
{
    [Table("fgo_profession")]
    public class Profession : BaseModel
    {
        [Key]
        public int pid { set; get; }
    }
}
