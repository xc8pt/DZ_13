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

namespace DZ_13
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<string> quotes = new List<string>
        {
            "Когда Стетхем говорит «Hello World!», мир отвечает «Простите, сэр».",
            "Стетхем не считает до десяти. Стетхем заставляет десять считаться.",
            "Стетхем не пишет код — он взламывает систему.",
            "Брутальность — это не навык, а состояние мозга Стетхема.",
            "Стетхем ходит по кругу while бесконечно быстро.",
            "Auf! выкатывает со дворов"
        };

        private readonly Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }
        private void NewQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            int idx = random.Next(quotes.Count);
            QuoteText.Text = quotes[idx];
        }
    }
}