using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebAPI.Model
{
    [Table("fgo_profession")]
    public class Profession : BaseModel
    {
        [Key]
        public int pid { set; get; }
    }
}
