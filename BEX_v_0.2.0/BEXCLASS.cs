using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BEX_v_0._2._0
{
    internal class BEXCLASS
    {
        public User User { get; set; }

        public string Mood { get; set; }
        public List<string> Notes { get; set; }
    }
    public class User
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public List<string> Interests { get; set; }
    }
}
