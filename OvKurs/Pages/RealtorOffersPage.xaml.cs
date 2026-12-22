using Microsoft.EntityFrameworkCore;
using OvKurs.Data;
using OvKurs.Services;
using OvKurs.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OvKurs.Pages
{
    public class RealtorOfferItem
    {
        public int IdOffer { get; set; }
        public int IdObj { get; set; }
        public int? IdRiel { get; set; }
        public string Адрес { get; set; } = "";
        public string Вид { get; set; } = "";
        public string Услуга { get; set; } = "";
        public int Цена { get; set; }
        public string Риелтор { get; set; } = "";
        public string Характеристики { get; set; } = "";
        public DateTime ДатаДобавления { get; set; }
    }

    public partial class RealtorOffersPage : Page
    {
        private enum OfferMode { All, Mine, Free }

        private OfferMode _mode = OfferMode.All;
        private List<int> _selectedCharacteristicIds = new();
        private DeminKursContext Db => DBService.Instance.Context;

        public RealtorOffersPage()
        {
            InitializeComponent();
            LoadOffers();
        }

        private int? GetCurrentRealtorId() =>
            Window.GetWindow(this) is MainWindow mw ? mw.CurrentRealtorId : null;

        private void LoadOffers()
        {
            int? myId = GetCurrentRealtorId();

            var offers = Db.Предложенияs
                .AsNoTracking()
                .Include(p => p.IdObjNavigation).ThenInclude(o => o.IdTypeObjNavigation)
                .Include(p => p.IdRielNavigation)
                .Include(p => p.IdUslNavigation)
                .OrderByDescending(p => p.ДатаДобавления)
                .ToList();

            if (_mode == OfferMode.Free)
                offers = offers.Where(p => p.IdRiel == null).ToList();
            else if (_mode == OfferMode.Mine && myId.HasValue)
                offers = offers.Where(p => p.IdRiel == myId.Value).ToList();

            var objIds = offers.Select(p => p.IdObj).Distinct().ToList();

            var objChars = Db.ХарактеристикиОбъектаs
                .AsNoTracking()
                .Where(x => objIds.Contains(x.IdObj))
                .Include(x => x.IdHarNavigation)
                .ToList()
                .GroupBy(x => x.IdObj)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => (x.IdHar, x.IdHarNavigation.Type)).Distinct().ToList());

            if (_selectedCharacteristicIds.Count > 0)
            {
                var filterSet = _selectedCharacteristicIds.ToHashSet();
                offers = offers.Where(p =>
                    objChars.TryGetValue(p.IdObj, out var list) &&
                    list.Any(c => filterSet.Contains(c.IdHar))).ToList();
            }

            lvOffers.ItemsSource = offers.Select(p => new RealtorOfferItem
            {
                IdOffer = p.IdOffer,
                IdObj = p.IdObj,
                IdRiel = p.IdRiel,
                Адрес = p.IdObjNavigation.Адрес,
                Вид = p.IdObjNavigation.IdTypeObjNavigation.Название,
                Услуга = p.IdUslNavigation.Название,
                Цена = p.Цена,
                Риелтор = p.IdRielNavigation != null ? p.IdRielNavigation.Фио : "Не прикреплён",
                Характеристики = objChars.TryGetValue(p.IdObj, out var list) && list.Count > 0
                    ? string.Join(", ", list.Select(c => c.Type))
                    : "—",
                ДатаДобавления = p.ДатаДобавления
            }).ToList();

            txtActiveFilter.Text = _selectedCharacteristicIds.Count == 0
                ? "Фильтр: нет"
                : $"Фильтр характеристик: {_selectedCharacteristicIds.Count}";
        }

        private void FreeOffers_Click(object sender, RoutedEventArgs e)
        {
            _mode = OfferMode.Free;
            LoadOffers();
        }

        private void AllOffers_Click(object sender, RoutedEventArgs e)
        {
            _mode = OfferMode.All;
            LoadOffers();
        }

        private void MyOffers_Click(object sender, RoutedEventArgs e)
        {
            _mode = OfferMode.Mine;
            LoadOffers();
        }

        private void FilterChars_Click(object sender, RoutedEventArgs e)
        {
            var win = new CharacteristicsFilterWindow(_selectedCharacteristicIds)
            {
                Owner = Window.GetWindow(this)
            };

            if (win.ShowDialog() == true)
            {
                _selectedCharacteristicIds = win.SelectedIds;
                LoadOffers();
            }
        }

        private void Attach_Click(object sender, RoutedEventArgs e)
        {
            if (lvOffers.SelectedItem is not RealtorOfferItem item)
            {
                MessageBox.Show("Выберите предложение в списке.");
                return;
            }

            if (item.IdRiel != null)
            {
                MessageBox.Show("К этому предложению уже прикреплён риелтор.");
                return;
            }

            int? myId = GetCurrentRealtorId();
            if (!myId.HasValue)
            {
                MessageBox.Show("Не удалось определить текущего риелтора.");
                return;
            }

            var offer = Db.Предложенияs.Find(item.IdOffer);
            if (offer == null || offer.IdRiel != null)
            {
                LoadOffers();
                return;
            }

            offer.IdRiel = myId.Value;
            Db.SaveChanges();
            Db.ChangeTracker.Clear();

            MessageBox.Show("Вы успешно прикрепились к предложению.");
            LoadOffers();
        }

        private void OpenCard_Click(object sender, RoutedEventArgs e)
        {
            if (lvOffers.SelectedItem is not RealtorOfferItem item)
            {
                MessageBox.Show("Выберите объект в списке.");
                return;
            }

            OpenCard(item.IdOffer);
        }

        private void lvOffers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lvOffers.SelectedItem is RealtorOfferItem item)
                OpenCard(item.IdOffer);
        }

        private void OpenCard(int offerId)
        {
            var card = new ObjectCardWindow(offerId)
            {
                Owner = Window.GetWindow(this)
            };
            card.ShowDialog();
        }
    }
}