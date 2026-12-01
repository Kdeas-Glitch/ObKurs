using OvKurs.Pages;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OvKurs
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new MainPage());
        }//Scaffold-DbContext 'Server=localhost;Database=Demin_Kurs;User Id=student_04;Password=student_04;Trusted_Connection=True;TrustServerCertificate=True;'Microsoft.EntityFrameworkCore.SqlServer -o Models
    }
}