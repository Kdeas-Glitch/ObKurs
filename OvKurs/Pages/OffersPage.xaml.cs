using Microsoft.EntityFrameworkCore;
using OvKurs.Data;
using OvKurs.Models;
using OvKurs.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OvKurs.Pages
{
    public class OfferRow
    {
        public int IdOffer { get; set; }
        public int IdObj { get; set; }
        public int? IdRiel { get; set; }
        public int IdUsl { get; set; }
        public string Адрес { get; set; } = "";
        public string Риелтор { get; set; } = "";
        public string Услуга { get; set; } = "";
        public int Цена { get; set; }
        public int Наценка { get; set; }
        public bool Статус { get; set; }
        public string Описание { get; set; } = "";
        public string КомментарийОбъекта { get; set; } = "";
        public DateTime ДатаДобавления { get; set; }
    }

    public partial class OffersPage : Page
    {
        private readonly bool _isAdmin;
        private OfferRow? _selectedOffer;
        private DeminKursContext Db => DBService.Instance.Context;

        public OffersPage(bool isAdmin)
        {
            InitializeComponent();
            _isAdmin = isAdmin;
            pnlAdmin.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            btnClaim.Visibility = isAdmin ? Visibility.Collapsed : Visibility.Visible;
            LoadOffers();
        }

        private void LoadOffers()
        {
            var query = Db.Предложенияs
                .AsNoTracking()
                .Include(p => p.IdObjNavigation)
                .Include(p => p.IdRielNavigation)
                .Include(p => p.IdUslNavigation)
                .Select(p => new OfferRow
                {
                    IdOffer = p.IdOffer,
                    IdObj = p.IdObj,
                    IdRiel = p.IdRiel,
                    IdUsl = p.IdUsl,
                    Адрес = p.IdObjNavigation.Адрес,
                    Риелтор = p.IdRielNavigation != null ? p.IdRielNavigation.Фио : "Не прикреплён",
                    Услуга = p.IdUslNavigation.Название,
                    Цена = p.Цена,
                    Наценка = p.Наценка,
                    Статус = p.Статус,
                    Описание = p.Описание,
                    КомментарийОбъекта = string.IsNullOrWhiteSpace(p.IdObjNavigation.Комментарий)
                        ? "Комментарий отсутствует"
                        : p.IdObjNavigation.Комментарий,
                    ДатаДобавления = p.ДатаДобавления
                });

            string filterTag = (cbFilter?.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "all";
            if (filterTag == "free")
            {
                query = query.Where(p => p.IdRiel == null);
            }
            else if (filterTag == "mine" && Window.GetWindow(this) is MainWindow mw && mw.CurrentRealtorId != null)
            {
                int myId = mw.CurrentRealtorId.Value;
                query = query.Where(p => p.IdRiel == myId);
            }

            bool isAsc = (cbSortDate?.SelectedItem as ComboBoxItem)?.Tag?.ToString() == "asc";
            query = isAsc
                ? query.OrderBy(p => p.ДатаДобавления)
                : query.OrderByDescending(p => p.ДатаДобавления);

            dgOffers.ItemsSource = query.ToList();
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadOffers();
        }

        private void dgOffers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgOffers.SelectedItem is not OfferRow row)
            {
                _selectedOffer = null;
                txtObjComment.Text = "—";
                return;
            }

            _selectedOffer = row;
            txtObjComment.Text = row.КомментарийОбъекта;
            txtPrice.Text = row.Цена.ToString();
            txtMarkup.Text = row.Наценка.ToString();
            txtDesc.Text = row.Описание;
            chkStatus.IsChecked = row.Статус;
            btnClaim.IsEnabled = !_isAdmin && row.IdRiel == null;
        }

        private void ClaimOffer_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOffer == null)
            {
                MessageBox.Show("Выберите предложение.");
                return;
            }
            if (_selectedOffer.IdRiel != null)
            {
                MessageBox.Show("К этому предложению уже прикреплён риелтор.");
                return;
            }
            if (Window.GetWindow(this) is not MainWindow mw || mw.CurrentRealtorId is not int rielId)
            {
                MessageBox.Show("Текущий риелтор не определён.");
                return;
            }

            var offer = Db.Предложенияs.Find(_selectedOffer.IdOffer);
            if (offer == null || offer.IdRiel != null)
            {
                LoadOffers();
                return;
            }

            offer.IdRiel = rielId;
            Db.SaveChanges();
            Db.ChangeTracker.Clear();

            MessageBox.Show("Вы успешно прикрепились к предложению.");
            LoadOffers();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOffer == null ||
                !int.TryParse(txtPrice.Text, out int price) ||
                !int.TryParse(txtMarkup.Text, out int markup))
                return;

            var offer = Db.Предложенияs.Find(_selectedOffer.IdOffer);
            if (offer == null) return;

            offer.Цена = price;
            offer.Наценка = markup;
            offer.Описание = txtDesc.Text.Trim();
            offer.Статус = chkStatus.IsChecked == true;

            Db.SaveChanges();
            Db.ChangeTracker.Clear();
            LoadOffers();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOffer == null) return;
            var offer = Db.Предложенияs.Find(_selectedOffer.IdOffer);
            if (offer == null) return;

            try
            {
                Db.Предложенияs.Remove(offer);
                Db.SaveChanges();
                _selectedOffer = null;
                Db.ChangeTracker.Clear();
                LoadOffers();
            }
            catch (DbUpdateException)
            {
                Db.ChangeTracker.Clear();
                MessageBox.Show("Нельзя удалить предложение: по нему заключён контракт.");
            }
        }

        private void SendToAssign_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedOffer == null)
            {
                MessageBox.Show("Выберите предложение в таблице.");
                return;
            }

            if (Window.GetWindow(this) is MainWindow mw)
                mw.MainFrame.Navigate(new AssignPage(_selectedOffer));
        }
    }
}