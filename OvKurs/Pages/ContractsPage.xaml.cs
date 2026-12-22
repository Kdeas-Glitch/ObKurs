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
    public partial class ContractsPage : Page
    {
        private DeminKursContext Db => DBService.Instance.Context;

        public ContractsPage()
        {
            InitializeComponent();
            dpFrom.SelectedDate = new DateTime(DateTime.Now.Year, 1, 1);
            dpTo.SelectedDate = DateTime.Now.Date;
            LoadContracts();
        }

        private void LoadContracts()
        {
            if (dpFrom.SelectedDate == null || dpTo.SelectedDate == null) return;

            var from = dpFrom.SelectedDate.Value.Date;
            var to = dpTo.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            dgContracts.ItemsSource = Db.Контрактыs
                .AsNoTracking()
                .Include(c => c.IdClientNavigation)
                .Include(c => c.IdOfferNavigation).ThenInclude(p => p.IdObjNavigation)
                .Include(c => c.IdOfferNavigation).ThenInclude(p => p.IdUslNavigation)
                .Where(c => c.ДатаРегистрации >= from && c.ДатаРегистрации <= to)
                .Select(c => new
                {
                    c.IdCont,
                    Адрес = c.IdOfferNavigation.IdObjNavigation.Адрес,
                    Услуга = c.IdOfferNavigation.IdUslNavigation.Название,
                    Риелтор = Db.Риелторыs
                        .Where(r => r.IdRiel == c.IdRiel)
                        .Select(r => r.Фио)
                        .FirstOrDefault() ?? "—",
                    Клиент = c.IdClientNavigation != null ? c.IdClientNavigation.Фио : "—",
                    c.ДатаРегистрации,
                    c.ДатаРасторжения
                })
                .ToList();
        }

        private void Filter_Click(object sender, RoutedEventArgs e) => LoadContracts();
    }
}