using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesDemo
{
    public partial class Product
    {
        public bool HasAnythingInPickUpPoint
        {
            get { return Quantity <= 0; }
        }

        public bool HasHighDiscount
        {
            get { return Discount > 15; }
        }

        public decimal finalPrice
        {
            get { return Price * (100 - Discount) / 100; }
        }
        public int Quantity
        {
            get
            {
                return ProductSize.Sum(ps => ps.Quantity);
            }
        }
    }
}
