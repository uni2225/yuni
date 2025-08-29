using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Windows;
using System.Windows.Threading;
using yuni.Messages;

namespace yuni
{
    /// <summary>
    /// メインウィンドウを表します。
    /// </summary>
    public partial class MainWindow : Window, IRecipient<ShowTodoMessage>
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
            WeakReferenceMessenger.Default.RegisterAll(this);
        }

        private DispatcherTimer Timer { get; }

        /// <summary>
        /// Todo ウィンドウを表示するメッセージを受信したときに呼ばれます。
        /// </summary>
        /// <param name="message">受信したメッセージを表す ShowTodoMessage。</param>
        void IRecipient<ShowTodoMessage>.Receive(ShowTodoMessage message)
        {
            TodoWindow window = new()
            {
                Left = mainWindow.Left + 200,
                Top = mainWindow.Top + mainWindow.Height - 100,
                Owner = this
            };
            _ = window.ShowDialog();
        }

        private void Close(object sender, EventArgs e)
        {
            Close();
        }
    }
}