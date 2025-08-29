using System;

namespace yuni
{
    /// <summary>
    /// Todo リストの項目を表します。
    /// </summary>
    /// <param name="date">タスクの日付を表す DateOnly。</param>
    /// <param name="text">タスクの内容を表す文字列。</param>
    internal class TodoItem(DateOnly date, string text)
    {
        /// <summary>
        /// タスクの日付を取得または設定します。
        /// </summary>
        public DateOnly Date { get; set; } = date;

        /// <summary>
        /// タスクが完了したかどうかを取得または設定します。
        /// </summary>
        public bool IsDone { get; set; } = false;

        /// <summary>
        /// タスクの内容を取得または設定します。
        /// </summary>
        public string Text { get; set; } = text;
    }
}