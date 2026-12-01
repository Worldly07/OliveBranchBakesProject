using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OliveBranchBakesProject.Models;

namespace OliveBranchBakesProject.Services
{
    public class Cart
    {
        public List<OrderItem> Items { get; set; }

        public Cart()
        {
            Items = new List<OrderItem>();
        }

        public void AddItem(int productId, int quantity)
        {
            if (quantity <= 0)
            {
                return;
            }

            foreach (OrderItem item in Items)
            {
                if (item.ProductId == productId)
                {
                    item.Quantity += quantity;
                    return;
                }
            }

            Items.Add(new OrderItem
            {
                ProductId = productId,
                Quantity = quantity
            });
        }

        public void ChangeQuantity(int productId, int quantity)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (Items[i].ProductId == productId)
                {
                    if (quantity <= 0)
                    {
                        Items.RemoveAt(i);
                    }
                    else
                    {
                        Items[i].Quantity = quantity;
                    }

                    return;
                }
            }
        }

        public void RemoveItem(int productId)
        {
            ChangeQuantity(productId, 0);
        }

        public decimal GetSubtotal(List<Product> products)
        {
            decimal subtotal = 0;

            foreach (OrderItem item in Items)
            {
                foreach (Product product in products)
                {
                    if (item.ProductId == product.ProductId)
                    {
                        subtotal += product.Price * item.Quantity;
                    }
                }
            }

            return subtotal;
        }
    }
}
    

