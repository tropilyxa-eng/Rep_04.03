using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GorbanevTropkin.Class
{
    internal sealed class DB
    {
        public static GorbanevTropkinEntities1 db { get; } = new GorbanevTropkinEntities1();
       
    }
}
