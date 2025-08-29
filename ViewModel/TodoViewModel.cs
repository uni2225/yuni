using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;

namespace yuni.ViewModel
{
    /// <summary>
    /// セリフに関する ViewModel を表します。
    /// </summary>
    internal partial class TodoViewModel : ViewModelBase
    {
        /// <summary>
        /// TodoViewModel クラスの新しいインスタンスを初期化します。
        /// </summary>
        public TodoViewModel()
        {
            Text = "";

            if (File.Exists(JsonPath))
            {
                Contents = JsonSerializer.Deserialize<ObservableCollection<TodoItem>>(File.ReadAllText(JsonPath));
                return;
            }

            Contents = [
                new(new(2024, 6, 1), "test1"),
                new(new(2024, 6, 2), "test2"),
                ];
        }

        /// <summary>
        /// Toddo リストの内容を取得または設定します。
        /// </summary>
        public ObservableCollection<TodoItem> Contents { get; set; }

        /// <summary>
        /// 追加するタスクの内容を取得または設定します。
        /// </summary>
        [ObservableProperty]
        public partial string Text { get; set; }

        /// <summary>
        /// Todo リストのデータを保存する JSON ファイルのパスを取得します。
        /// </summary>
        private static string JsonPath => @"data.json";

        /// <summary>
        /// 項目を追加します。
        /// </summary>
        [RelayCommand]
        public void Add()
        {
            Contents.Add(new(new(2025, 8, 8), Text));
            Text = "";
        }

        /// <summary>
        /// 項目を削除します。
        /// </summary>
        [RelayCommand]
        public void Remove()
        {
            for (int i = Contents.Count - 1; i >= 0; i--)
            {
                if (Contents[i].IsDone)
                {
                    Contents.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 項目を保存します。
        /// </summary>
        [RelayCommand]
        public void Save() => File.WriteAllText(JsonPath, JsonSerializer.Serialize(Contents));
    }
}