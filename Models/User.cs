using SmartHome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeAutomation.Models
{
    public class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Role Role { get; set; }
        public User(string id, string name, Role role)
        {
            Id = id;
            Name = name;
            Role = role;
        }
        public string GetInfo()
        {
            return "User: "+Name+" ("+Role.ToString()+")";
        }
    }
}
