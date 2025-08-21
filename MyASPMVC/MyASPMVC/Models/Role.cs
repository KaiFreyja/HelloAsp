using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyASPMVC.Models
{
    [Table("fgo_role")]
    public class Role : BaseModel
    {
        [Key]
        public int rid { set; get; }
        public int pid { set; get; }
        public int gid { set; get; }
        public int rarity { set; get; }
    }
}
