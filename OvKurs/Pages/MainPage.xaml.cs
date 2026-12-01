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

        public List<ВидыОбъектов> types { get; set; } = new();

        static private readonly DeminKursContext _db = DBService.Instance.Context;
        public MainPage()
        {
            InitializeComponent();

            types.Clear();

            var t = _db.ВидыОбъектовs.ToList();

            foreach(var i in t)
            {
                types.Add(i);
            }



            DataContext = this;

            GetList();

        }

        void GetList()
        {
            list.Clear();

            var l = _db.Предложенияs
                .Include(p => p.IdObjNavigation)
                .Include(p=> p.IdObjNavigation.IdTypeObjNavigation)
                .Include(p=>p.IdUslNavigation)
                .Include(p=>p.IdRielNavigation)
                .ToList();

            foreach (var i in l)
            {
                list.Add(i);
            }
        }
    }
}
