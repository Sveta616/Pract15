using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pract15.Models;

namespace Pract15.Service
{
    public class DBService
    {
        private ElectonicStorePr15 context;
        public ElectonicStorePr15 Context => context;

        private static DBService? instance;
        public static DBService Instance
        {
            get
            {
                if (instance == null)
                    instance = new DBService();
                return instance;
            }
        }

        private DBService()
        {
            context = new ElectonicStorePr15();
        }
    }

}
