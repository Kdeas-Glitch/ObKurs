using Microsoft.EntityFrameworkCore;
using OvKurs.Models;
using OvKurs.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OvKurs.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
            var realtors = DBService.Instance.Context.Риелторыs.AsNoTracking().ToList();
            cbRealtors.ItemsSource = realtors;
            if (realtors.Count > 0) cbRealtors.SelectedIndex = 0;
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow mw)
                mw.LoginAsAdmin();
        }

        private void Realtor_Click(object sender, RoutedEventArgs e)
        {
            if (cbRealtors.SelectedItem is not Риелторы r)
            {
                MessageBox.Show("Выберите риелтора из списка.");
                return;
            }

            if (Window.GetWindow(this) is MainWindow mw)
                mw.LoginAsRealtor(r.IdRiel, r.Фио);
        }
    }
}