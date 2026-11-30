using System.Windows.Forms;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OliveBranchBakesProject.Models
{
    public class Customer
    {
        public string CustomerId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public int PreviousOrderCount { get; set; }

        // Parameterless constructor for JSON
        public Customer()
        {
        }

        // Constructor for creating customers
        public Customer(string customerId, string name, string email, string phone)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            Phone = phone;
            PreviousOrderCount = 0;
        }
    }
}
