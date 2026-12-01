using OvKurs.Models;

namespace OvKurs.Service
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
