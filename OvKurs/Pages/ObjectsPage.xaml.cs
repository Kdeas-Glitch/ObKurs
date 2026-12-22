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
    public partial class ObjectsPage : Page
    {
        private int? _selectedId;
        private DeminKursContext Db => DBService.Instance.Context;

        public ObjectsPage(bool isAdmin)
        {
            InitializeComponent();
            pnlAdmin.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            LoadDictionaries();
            LoadObjects();
        }

        private void LoadDictionaries()
        {
            cbType.ItemsSource = Db.ВидыОбъектовs.AsNoTracking().ToList();
            cbClient.ItemsSource = Db.Клиентыs.AsNoTracking().ToList();
        }

        private void LoadObjects()
        {
            dgObjects.ItemsSource = Db.Объектыs
                .AsNoTracking()
                .Include(o => o.IdTypeObjNavigation)
                .Include(o => o.IdClientNavigation)
                .Select(o => new
                {
                    o.IdObj,
                    o.Адрес,
                    o.IdTypeObj,
                    ВидОбъекта = o.IdTypeObjNavigation.Название,
                    o.Площадь,
                    o.IdClient,
                    Клиент = o.IdClientNavigation != null ? o.IdClientNavigation.Фио : "—",
                    o.Комментарий
                })
                .ToList();
        }

        private void dgObjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dynamic? row = dgObjects.SelectedItem;
            if (row == null) return;

            _selectedId = (int)row.IdObj;
            txtAddress.Text = row.Адрес;
            cbType.SelectedValue = row.IdTypeObj;
            txtArea.Text = row.Площадь.ToString();
            cbClient.SelectedValue = row.IdClient;
            txtComment.Text = row.Комментарий ?? "";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAddress.Text) ||
                cbType.SelectedValue is not int typeId ||
                !double.TryParse(txtArea.Text, out double area))
            {
                MessageBox.Show("Проверьте адрес, вид объекта и площадь.");
                return;
            }

            Db.Объектыs.Add(new Объекты
            {
                Адрес = txtAddress.Text.Trim(),
                IdTypeObj = typeId,
                Площадь = area,
                IdClient = cbClient.SelectedValue as int?,
                Комментарий = string.IsNullOrWhiteSpace(txtComment.Text) ? null : txtComment.Text.Trim()
            });

            Db.SaveChanges();
            Db.ChangeTracker.Clear();
            LoadObjects();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == null || cbType.SelectedValue is not int typeId || !double.TryParse(txtArea.Text, out double area))
                return;

            var obj = Db.Объектыs.Find(_selectedId.Value);
            if (obj == null) return;

            obj.Адрес = txtAddress.Text.Trim();
            obj.IdTypeObj = typeId;
            obj.Площадь = area;
            obj.IdClient = cbClient.SelectedValue as int?;
            obj.Комментарий = string.IsNullOrWhiteSpace(txtComment.Text) ? null : txtComment.Text.Trim();

            Db.SaveChanges();
            Db.ChangeTracker.Clear();
            LoadObjects();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedId == null) return;
            var obj = Db.Объектыs.Find(_selectedId.Value);
            if (obj == null) return;

            try
            {
                Db.Объектыs.Remove(obj);
                Db.SaveChanges();
                _selectedId = null;
                Db.ChangeTracker.Clear();
                LoadObjects();
            }
            catch (DbUpdateException)
            {
                Db.ChangeTracker.Clear();
                MessageBox.Show("Нельзя удалить объект: есть связанные предложения или характеристики.");
            }
        }
    }
}