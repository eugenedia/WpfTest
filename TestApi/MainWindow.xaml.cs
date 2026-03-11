using System.Net.Http;
using System.Windows;

namespace TestApi
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Connect_Click(object sender, RoutedEventArgs e)
        {
            var url = $"http://localhost:5150/CallDatabase/OpenConnection";

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(url);

            await client.GetAsync(url);
        }

        private async void GetSqlVersion_Click(object sender, RoutedEventArgs e)
        {
            var url = $"http://localhost:5150/CallDatabase/GetSqlVersion";

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(url);

            var response = await client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                txtVersion.Text = responseString;
            }
        }

        private async void Disconnect_Click(object sender, RoutedEventArgs e)
        {
            var url = $"http://localhost:5150/CallDatabase/CloseConnection";

            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(url);

            await client.GetAsync(url);
        }
    }
}