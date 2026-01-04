using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;

namespace Dznumber9_zoopark_
{
    public class Animal
    {
        public int Age { set; get; }

        public string ?Name {set;get;}



        public virtual void Zvuk()
        {
            Console.WriteLine("Animal sound");
        }


    }
}
