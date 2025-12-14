using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Федотов_3._2_ИСиП_2.AppData
{
    internal class Connect
    {
        public static DatabaseEntities1 c;
        public static DatabaseEntities1 context
        {
            get
            {
                if (c == null)
                
                    c = new DatabaseEntities1();
                    return c;
                
            }
        }

    }
}
