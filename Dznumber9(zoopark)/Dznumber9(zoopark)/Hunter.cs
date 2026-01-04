using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Dznumber9_zoopark_
{
    public class Hunter: Animal
    {
        protected string _typefood;
        public Hunter()
        {
           
            _typefood = "meat";
        }
    }
}
