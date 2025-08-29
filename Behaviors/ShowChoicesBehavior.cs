using Microsoft.Xaml.Behaviors;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace yuni.Behaviors
{
    internal class ShowChoicesBehavior : Behavior<Grid>
    {
        /// <summary>
        /// コンテキストメニューを表示するコマンドの依存プロパティ。
        /// </summary>
        public static readonly DependencyProperty ShowChoicesCommandProperty =
            DependencyProperty.Register(nameof(ShowChoicesCommand), typeof(ICommand), typeof(ShowChoicesBehavior));

        /// <summary>
        /// コンテキストメニューを表示するコマンドを取得または設定します。
        /// </summary>
        public ICommand ShowChoicesCommand
        {
            get => (ICommand)GetValue(ShowChoicesCommandProperty);
            set => SetValue(ShowChoicesCommandProperty, value);
        }

        /// <summary>
        /// ドラッグか判断する閾値を取得します。
        /// </summary>
        private static double DragThreshold => 10.0;

        /// <summary>
        /// マウスがドラッグしたかどうかを取得します。
        /// </summary>
        private bool IsDragged
        {
            get
            {
                Vector diff = MouseDownLocation - MouseUpLocation;
                return Math.Abs(diff.X) > DragThreshold || Math.Abs(diff.Y) > DragThreshold;
            }
        }

        /// <summary>
        /// 前回マウスが押された座標を取得または設定します。
        /// </summary>
        private Point MouseDownLocation { get; set; }

        /// <summary>
        /// 前回マウスが離された座標を取得または設定します。
        /// </summary>
        private Point MouseUpLocation { get; set; }

        /// <summary>
        /// Behavior が関連オブジェクトに登録されたときに呼ばれます。
        /// </summary>
        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.PreviewMouseLeftButtonDown += MouseDown;
            AssociatedObject.PreviewMouseLeftButtonUp += MouseUp;
        }

        /// <summary>
        /// Behavior が関連オブジェクトから解除されたときに呼ばれます。
        /// </summary>
        protected override void OnDetaching()
        {
            AssociatedObject.PreviewMouseLeftButtonDown -= MouseDown;
            AssociatedObject.PreviewMouseLeftButtonUp -= MouseUp;
            base.OnDetaching();
        }

        /// <summary>
        /// マウスが押されたときに呼ばれます。
        /// </summary>
        /// <param name="sender">イベントを発生させた object。</param>
        /// <param name="e">イベント情報を表す MouseButtonEventArgs。</param>
        private void MouseDown(object sender, MouseButtonEventArgs e)
        {
            Window mainWindow = Window.GetWindow(AssociatedObject);
            MouseDownLocation = new(mainWindow.Left, mainWindow.Top);
        }

        /// <summary>
        /// マウスが離されたときに呼ばれます。
        /// </summary>
        /// <param name="sender">イベントを発生させた object。</param>
        /// <param name="e">イベント情報を表す MouseButtonEventArgs。</param>
        private void MouseUp(object sender, MouseButtonEventArgs e)
        {
            Window mainWindow = Window.GetWindow(AssociatedObject);
            MouseUpLocation = new(mainWindow.Left, mainWindow.Top);
            if (IsDragged || MouseDownLocation == new Point(0, 0))
            {
                return;
            }
            MouseDownLocation = new Point(0, 0);
            ShowChoicesCommand?.Execute(null);
        }
    }
}