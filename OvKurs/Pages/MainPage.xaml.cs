using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using OvKurs.Models;
using OvKurs.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OvKurs.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public ObservableCollection<Предложения> list { get; set; } = new();
        public List<Предложения> Nlist { get; set; } = new();

        public List<ВидыОбъектов> types { get; set; } = new();
        public List<Услуги> uslugi { get; set; } = new();

        public bool Enab { get; set; } = false;


        public string Ftypes = "";

        public string Fuslug= "";
        
        public string Fhar { get; set; } = "";

        public List<ХарактеристикиОбъекта> hlist;

        static private readonly DeminKursContext _db = DBService.Instance.Context;
        public MainPage()
        {
            InitializeComponent();

            types.Clear();

           // types = _db.ВидыОбъектовs.ToList();

            //foreach(var i in t)
            //{
            //    types.Add(i);
            //}

        //    uslugi = _db.Услугиs.ToList();

            //foreach (var i in u)
            //    uslugi.Add(i);


        //    hlist = _db.ХарактеристикиОбъектаs.ToList();


            DataContext = this;

            GetList();

        }

        void FilterList()
        {
            List<Предложения> w = Nlist;

            if (Ftypes != "")
            {
                w = w.Where(i => i.IdObjNavigation.IdTypeObjNavigation.Название == Ftypes).ToList();
            }
            if (Fuslug != "")
            {
                w = w.Where(i => i.IdUslNavigation.Название == Fuslug).ToList();
            }
            if (Fhar != "")
            {
                string[] s = Fhar.Split(' ');
                foreach(var i in s)
                {
                    int d = hlist.FirstOrDefault(K => K.IdHarNavigation.Type == i).IdHar;

                    if (d == -1)
                        continue;

                    w = w.Where(q => q.IdObjNavigation.ХарактеристикиОбъектаs.Contains(hlist[d])).ToList();
                }
            }

            Console.WriteLine();
        }


        void GetList()
        {
            list.Clear();
            //if(Nlist.Count==0)
            //    Nlist = _db.Предложенияs
            //        .Include(p => p.IdObjNavigation)
            //        .Include(p=> p.IdObjNavigation.IdTypeObjNavigation)
            //        .Include(p=>p.IdUslNavigation)
            //        .Include(p=>p.IdRielNavigation)
            //        .ToList();

            foreach (var i in Nlist)
            {

                list.Add(i);
            }
        }

        private void TypesChanged(object sender, SelectionChangedEventArgs e)
        {

            FilterList();
        }
    }
}
