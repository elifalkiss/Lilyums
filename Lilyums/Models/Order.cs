using System.ComponentModel.DataAnnotations;

namespace Lilyums.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public string UserEmail { get; set; } = null!;

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public decimal TotalPrice { get; set; }

        public List<OrderItem> Items { get; set; }

        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string PaymentMethod { get; set; }

    }
}
