using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dznumber9_zoopark_
{
    public class Elefan: Vegan
    {
        private string _likeFood;

        public Elefan(string likeFood = "fish")
        {
            _likeFood = likeFood;
        }

        public override void Zvuk()
        {
            Console.WriteLine("myau");
        }
        public override string ToString()
        {
            return ($"this cat name is {Name}, it's age {Age},favoryte food it's{_likeFood}");
        }
    }
}
