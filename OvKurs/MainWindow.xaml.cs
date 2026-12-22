using System.Windows;
using OvKurs.Pages;

namespace OvKurs
{
    public partial class MainWindow : Window
    {
        public bool IsAdmin { get; private set; }
        public int? CurrentRealtorId { get; private set; }

        public MainWindow()
        {
            InitializeComponent();
            NavigateToLogin();
        }

        public void NavigateToLogin()
        {
            IsAdmin = false;
            CurrentRealtorId = null;
            NavBar.Visibility = Visibility.Collapsed;
            Title = "Demin_Kurs — Вход";
            MainFrame.Navigate(new LoginPage());
        }

        public void LoginAsAdmin()
        {
            IsAdmin = true;
            CurrentRealtorId = null;
            NavBar.Visibility = Visibility.Visible;
            btnNavAssign.Visibility = Visibility.Visible;
            txtRole.Text = "Администратор";
            Title = "Demin_Kurs [Администратор]";
            MainFrame.Navigate(new ObjectsPage(true));
        }

        public void LoginAsRealtor(int realtorId, string realtorName)
        {
            IsAdmin = false;
            CurrentRealtorId = realtorId;
            NavBar.Visibility = Visibility.Visible;
            btnNavAssign.Visibility = Visibility.Collapsed;
            txtRole.Text = $"Риелтор: {realtorName}";
            Title = $"Demin_Kurs [Риелтор: {realtorName}]";
            MainFrame.Navigate(new RealtorOffersPage());
        }

        private void NavObjects_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ObjectsPage(IsAdmin));

        private void NavOffers_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new OffersPage(IsAdmin));

        private void NavAssign_Click(object sender, RoutedEventArgs e)
        {
            if (IsAdmin) MainFrame.Navigate(new AssignPage());
        }

        private void NavContracts_Click(object sender, RoutedEventArgs e) =>
            MainFrame.Navigate(new ContractsPage());

        private void Logout_Click(object sender, RoutedEventArgs e) =>
            NavigateToLogin();
    }
}