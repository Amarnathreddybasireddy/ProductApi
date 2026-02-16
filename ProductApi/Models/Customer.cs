using System.ComponentModel.DataAnnotations;

namespace ProductApi.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; }

        public string Address { get; set; }

        public int PhoneNumber { get; set; }
    }
}
