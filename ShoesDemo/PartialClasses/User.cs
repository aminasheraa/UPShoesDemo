using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesDemo
{
    partial class User
    {
        public bool IsAdmin { get => RoleID == 1 ? true : false; }
    }
}
