using Microsoft.EntityFrameworkCore;
using OvKurs.Services;
using System.Linq;
using System.Windows;

namespace OvKurs.Windows
{
    public partial class ObjectCardWindow : Window
    {
        public ObjectCardWindow(int offerId)
        {
            InitializeComponent();
            LoadCard(offerId);
        }

        private void LoadCard(int offerId)
        {
            var db = DBService.Instance.Context;

            var offer = db.Предложенияs
                .AsNoTracking()
                .Include(p => p.IdObjNavigation).ThenInclude(o => o.IdTypeObjNavigation)
                .Include(p => p.IdRielNavigation)
                .Include(p => p.IdUslNavigation)
                .FirstOrDefault(p => p.IdOffer == offerId);

            if (offer == null)
            {
                MessageBox.Show("Предложение не найдено.");
                Close();
                return;
            }

            var obj = offer.IdObjNavigation;
            txtAddress.Text = obj.Адрес;
            txtTypeAndArea.Text = $"{obj.IdTypeObjNavigation.Название} • {obj.Площадь} м²";
            txtService.Text = offer.IdUslNavigation.Название;

            long totalPrice = (long)offer.Цена + offer.Наценка;
            txtPrice.Text = $"{totalPrice:N0} ₽ (база: {offer.Цена:N0} ₽, наценка: {offer.Наценка:N0} ₽)";
            txtRealtor.Text = offer.IdRielNavigation != null ? offer.IdRielNavigation.Фио : "Свободно (без риелтора)";
            txtDescription.Text = string.IsNullOrWhiteSpace(offer.Описание) ? "Описание отсутствует." : offer.Описание;
            txtComment.Text = string.IsNullOrWhiteSpace(obj.Комментарий) ? "Примечаний нет." : obj.Комментарий;

            var chars = db.ХарактеристикиОбъектаs
                .AsNoTracking()
                .Where(x => x.IdObj == obj.IdObj)
                .Include(x => x.IdHarNavigation)
                .Select(x => x.IdHarNavigation.Type)
                .Distinct()
                .ToList();

            icCharacteristics.ItemsSource = chars.Count > 0 ? chars : new() { "Не указаны" };
        }
    }
}