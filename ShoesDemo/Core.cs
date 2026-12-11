using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesDemo
{
    internal class Core
    {
        public static DemoShoesEntities Context = new DemoShoesEntities();
        public static User CurrentUser { get; set; }

    }
}
