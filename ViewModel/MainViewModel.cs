using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Windows;
using yuni.Messages;

namespace yuni.ViewModel
{
    /// <summary>
    /// メインウィンドウの ViewModel を表します。
    /// </summary>
    internal partial class MainViewModel : ViewModelBase
    {
        /// <summary>
        /// MainViewModel クラスの新しいインスタンスを初期化します。
        /// </summary>
        public MainViewModel()
            : base()
        {
            IsActive = true;
        }

        /// <summary>
        /// ウィンドウの位置を取得または設定します。
        /// </summary>
        [ObservableProperty]
        public partial Point Location { get; set; }

        /// <summary>
        /// Todoウィンドウを表示するコマンドを送信します。
        /// </summary>
        [RelayCommand]
        public static void ShowTodoWindow() => _ = WeakReferenceMessenger.Default.Send(new ShowTodoMessage());
    }
}