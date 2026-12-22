using OvKurs.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OvKurs.Services
{
    public class DBService

    {

        private DBService()

        {

            context = new DeminKursContext();

        }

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

        private DeminKursContext context;

        public DeminKursContext Context => context;

    }
}
