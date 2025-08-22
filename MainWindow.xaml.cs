using System.Windows;
using System.Windows.Threading;

namespace yuni
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            Timer = new()
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            Timer.Tick += (sender, e) => textBlock.Text = DateTime.Now.ToString("HH:mmです");
            Timer.Start();

            MouseLeftButtonDown += (sender, e) => DragMove();
        }

        private DispatcherTimer Timer { get; }

        private void Close(object sender, EventArgs e)
        {
            Close();
        }
    }
}