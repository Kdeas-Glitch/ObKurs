using Microsoft.EntityFrameworkCore;
using OvKurs.Data;
using OvKurs.Models;
using OvKurs.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OvKurs.Pages
{
    public class RealtorRow
    {
        public int IdRiel { get; set; }
        public string Фио { get; set; } = "";
        public int ПроцентнаяСтавка { get; set; }
        public string Специализации { get; set; } = "";
    }

    public partial class AssignPage : Page
    {
        private DeminKursContext Db => DBService.Instance.Context;

        public AssignPage(OfferRow? preset = null)
        {
            InitializeComponent();
            LoadData();
            if (preset != null) ApplyPreset(preset);
        }

        private void LoadData()
        {
            cbObj.ItemsSource = Db.Объектыs
                .AsNoTracking()
                .Include(o => o.IdTypeObjNavigation)
                .Select(o => new
                {
                    o.IdObj,
                    Отображение = $"{o.Адрес} ({o.IdTypeObjNavigation.Название}, {o.Площадь} м²)",
                    Комментарий = string.IsNullOrWhiteSpace(o.Комментарий) ? "Комментарий отсутствует" : o.Комментарий
                })
                .ToList();

            cbUsl.ItemsSource = Db.Услугиs.AsNoTracking().ToList();

            dgRealtors.ItemsSource = Db.Риелторыs
                .AsNoTracking()
                .Include(r => r.IdTypeObjs)
                .Select(r => new RealtorRow
                {
                    IdRiel = r.IdRiel,
                    Фио = r.Фио,
                    ПроцентнаяСтавка = r.ПроцентнаяСтавка,
                    Специализации = r.IdTypeObjs.Any()
                        ? string.Join(", ", r.IdTypeObjs.Select(v => v.Название))
                        : "Не указана"
                })
                .ToList();
        }

        private void ApplyPreset(OfferRow preset)
        {
            cbObj.SelectedValue = preset.IdObj;
            cbUsl.SelectedValue = preset.IdUsl;
            txtPrice.Text = preset.Цена.ToString();
            txtMarkup.Text = preset.Наценка.ToString();
            txtDesc.Text = preset.Описание;

            if (preset.IdRiel == null)
            {
                chkUnassigned.IsChecked = true;
            }
            else if (dgRealtors.ItemsSource is IEnumerable<RealtorRow> realtors)
            {
                var current = realtors.FirstOrDefault(r => r.IdRiel == preset.IdRiel.Value);
                if (current != null)
                {
                    dgRealtors.SelectedItem = current;
                    dgRealtors.ScrollIntoView(current);
                }
            }
        }

        private void chkUnassigned_Changed(object sender, RoutedEventArgs e)
        {
            dgRealtors.IsEnabled = chkUnassigned.IsChecked != true;
        }

        private void cbObj_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dynamic? row = cbObj.SelectedItem;
            if (row != null) txtComment.Text = row.Комментарий;
        }

        private void Assign_Click(object sender, RoutedEventArgs e)
        {
            if (cbObj.SelectedValue == null || !int.TryParse(cbObj.SelectedValue.ToString(), out int objId))
            {
                MessageBox.Show("Выберите объект.");
                return;
            }
            if (cbUsl.SelectedValue == null || !int.TryParse(cbUsl.SelectedValue.ToString(), out int uslId))
            {
                MessageBox.Show("Выберите услугу.");
                return;
            }

            int? rielId = null;
            if (chkUnassigned.IsChecked != true)
            {
                if (dgRealtors.SelectedItem is not RealtorRow realtor)
                {
                    MessageBox.Show("Выберите риелтора или отметьте «Создать без риелтора».");
                    return;
                }
                rielId = realtor.IdRiel;
            }

            if (!int.TryParse(txtPrice.Text, out int price) || !int.TryParse(txtMarkup.Text, out int markup))
            {
                MessageBox.Show("Введите корректные цену и наценку.");
                return;
            }

            Db.Предложенияs.Add(new Предложения
            {
                IdObj = objId,
                IdRiel = rielId,
                IdUsl = uslId,
                Цена = price,
                Наценка = markup,
                Описание = txtDesc.Text.Trim(),
                Статус = true,
                ДатаДобавления = DateTime.Now
            });

            Db.SaveChanges();
            Db.ChangeTracker.Clear();

            MessageBox.Show("Предложение создано.");
            if (Window.GetWindow(this) is MainWindow mw)
                mw.MainFrame.Navigate(new OffersPage(mw.IsAdmin));
        }
    }
}