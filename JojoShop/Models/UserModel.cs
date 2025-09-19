using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JojoShop.Models
{
    public class UserModel
    {
        int ID { get; set; }
        public string UserName { get; set; }
        public string UserPassword { get; set; }
    }
}