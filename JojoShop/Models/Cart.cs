using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JojoShop.Models
{
    public class Cart
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }

        //Contructor
        public Cart(Product P, int Q)
        {
            Product = P;
            Quantity = Q;
        }
    }
}