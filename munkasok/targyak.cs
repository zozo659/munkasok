using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace munkasok
{
    public class Targyak
    {
        public int azonosito { get; set; }
        public string nev { get; set; }
        public string anyag { get; set; }
        public Meretek meretek { get; set; }
        public int ar { get; set; }
        public bool keszleten { get; set; }


    }
}
