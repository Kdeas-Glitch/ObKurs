using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using OvKurs.Models;
using OvKurs.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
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
    public partial class MainPage : Page, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void RaisePropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        public ObservableCollection<Предложения> list { get; set; } = new();
        public List<Предложения> Nlist { get; set; } = new();

        public List<ВидыОбъектов> types { get; set; } = new();
        public List<Услуги> uslugi { get; set; } = new();

        public bool Enab { get; set; } = false;


        public int Ftypes { get; set; } = -1;

        public int Fuslug { get; set; } = -1;

        private int _count;
        public int Count
            {
                get => _count;
                set
                {
                    if (_count == value) return;
                    _count = value;
                    RaisePropertyChanged();
                }
            }
        public int Maxim { get; set; } = 0;
        


        static private readonly DeminKursContext _db = DBService.Instance.Context;

        private ObservableCollection<SelectableItem<Характеристика>> _roomItems = new();

        public List<Характеристика> SelectedRooms { get; private set; } = new();
        public MainPage()
        {
            InitializeComponent();

            types.Clear();

            var sourceRooms = _db.Характеристикаs.ToList();
            LoadSelectableItems(sourceRooms, SelectedRooms);
            RoomsItemsControl.ItemsSource = _roomItems;

            types = _db.ВидыОбъектовs.ToList();


            uslugi = _db.Услугиs.ToList();

            

            DataContext = this;

            GetList();

            Count = Nlist.Count;

            Maxim = Nlist.Count;

        }

        private void LoadSelectableItems(IEnumerable<Характеристика> source, IEnumerable<Характеристика> previouslySelected)
        {
            var selectedIds = previouslySelected.Select(x => x.IdHar).ToHashSet();

            _roomItems.Clear();
            foreach (var option in source)
            {
                _roomItems.Add(new SelectableItem<Характеристика>(
                    option,
                    option.Type,
                    selectedIds.Contains(option.IdHar)
                ));
            }
        }

        private void SaveAndCloseFilterWindow()
        {
            SelectedRooms = _roomItems
                .Where(x => x.IsSelected)
                .Select(x => x.Item)
                .ToList();

            BackdropOverlay.Visibility = Visibility.Collapsed;
            FilterList();
        }

        void FilterList()
        {
            IEnumerable<Предложения> w = Nlist;

            if (Ftypes != -1)
            {
                var selectedTypeName = types[Ftypes].Название;
                w = w.Where(i => i.IdObjNavigation?.IdTypeObjNavigation?.Название == selectedTypeName);
            }

            if (Fuslug != -1)
            {
                var selectedUslugaName = uslugi[Fuslug].Название;
                w = w.Where(i => i.IdUslNavigation?.Название == selectedUslugaName);
            }

            if (SelectedRooms != null && SelectedRooms.Count > 0)
            {
                var selectedIds = SelectedRooms.Select(r => r.IdHar).Distinct().ToList();

                w = w.Where(q =>
                {
                    var objHarIds = q.IdObjNavigation?.ХарактеристикиОбъектаs?
                        .Select(h => h.IdHar)
                        .ToHashSet();

                    if (objHarIds == null) return false;


                    return selectedIds.All(id => objHarIds.Contains(id));
                });
            }

            var result = w.ToList();

            list.Clear();
            foreach (var i in result)
            {
                list.Add(i);
            }

            Count = list.Count;


        }


        void GetList()
        {
            list.Clear();
            if (Nlist.Count == 0)
                Nlist = _db.Предложенияs
                    .Include(p => p.IdObjNavigation)
                    .ThenInclude(o => o.IdTypeObjNavigation)
                    .Include(p => p.IdUslNavigation)
                    .Include(p => p.IdObjNavigation)
                    .ThenInclude(o => o.ХарактеристикиОбъектаs)
                    .Include(p => p.IdRielNavigation)
                    .ToList();

            foreach (var i in Nlist)
            {
                list.Add(i);
            }
        }

        private void TypesChanged(object sender, SelectionChangedEventArgs e)
        {

            FilterList();
        }

        private void HarWindow(object sender, RoutedEventArgs e)
        {
            BackdropOverlay.Visibility = Visibility.Visible;
        }

        private void Backdrop_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SaveAndCloseFilterWindow();
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
        }

        private void CloseFilters_Click(object sender, RoutedEventArgs e)
        {
            SaveAndCloseFilterWindow();
        }
    }
}
