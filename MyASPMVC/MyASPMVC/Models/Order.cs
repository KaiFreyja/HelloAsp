using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyASPMVC.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int order_id { set; get; }
        public int customer_id { set; get; }
        public DateTime order_date { set; get; }
        public int amount { set; get; }
    }
}
