using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvaloniaApplication1
{
    /// <summary>
    /// Avalonia 消息提示框类，保持和MAUI版一致的调用风格
    /// </summary>
    public static class MessageBox
    {
        /// <summary>
        /// 消息框按钮类型（对应WPF MessageBoxButton）
        /// </summary>
        public enum MessageBoxButton
        {
            OK,
            OKCancel,
            YesNo,
            YesNoCancel
        }

        /// <summary>
        /// 消息框结果（对应WPF MessageBoxResult）
        /// </summary>
        public enum MessageBoxResult
        {
            None,
            OK,
            Cancel,
            Yes,
            No
        }

        /// <summary>
        /// 消息框图标类型
        /// </summary>
        public enum MessageBoxImage
        {
            None,
            Information,
            Warning,
            Error,
            Question
        }

        #region 核心静态方法（保持原有重载风格）

        public static Task<MessageBoxResult> Show(string text)
        {
            return Show(text, string.Empty, MessageBoxButton.OK, MessageBoxImage.None);
        }

        public static Task<MessageBoxResult> Show(string text, string caption)
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.None);
        }

        public static Task<MessageBoxResult> Show(string text, string caption, MessageBoxButton button)
        {
            return Show(text, caption, button, MessageBoxImage.None);
        }

        public static async Task<MessageBoxResult> Show(string text, string caption, MessageBoxButton button, MessageBoxImage image)
        {
            // 创建Avalonia窗口作为消息框容器
            var messageBoxWindow = new Window
            {
                Title = string.IsNullOrEmpty(caption) ? "提示" : caption,
                Width = 360,
                Height = 220,
                // Avalonia 窗口不可缩放用 CanResize = false
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = Brushes.White,
                Padding = new Thickness(20)
            };

            // 获取当前活跃窗口作为父窗口（居中显示）
            var desktopLifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
            var mainWindow = desktopLifetime?.MainWindow;

            // 根布局
            var rootLayout = new StackPanel
            {
                Spacing = 15,
                VerticalAlignment = VerticalAlignment.Center
            };

            // 1. 图标 + 文本区域
            var iconTextPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            iconTextPanel.Children.Add(GetIconImage(image));
            iconTextPanel.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 16,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 280
            });
            rootLayout.Children.Add(iconTextPanel);

            // 2. 按钮区域
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 10,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // 生成按钮并绑定点击事件
            var tcs = new TaskCompletionSource<MessageBoxResult>();
            var buttonList = GetButtonSet(button, messageBoxWindow, tcs);
            foreach (var btn in buttonList)
            {
                buttonPanel.Children.Add(btn);
            }
            rootLayout.Children.Add(buttonPanel);

            messageBoxWindow.Content = rootLayout;

            // 显示窗口并等待结果
            if (mainWindow != null)
            {
                // 指定 Owner 的对话框
                _ = messageBoxWindow.ShowDialog(mainWindow);
            }
            else
            {
                // 没有主窗口时直接 Show
                messageBoxWindow.Show();
            }

            var result = await tcs.Task;

            // 关闭窗口（如果仍然打开）
            messageBoxWindow.Close();
            return result;
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 创建Avalonia图标控件
        /// </summary>
        private static Control GetIconImage(MessageBoxImage image)
        {
            // 默认空控件
            var emptyControl = new Border { Width = 0, Height = 0 };

            switch (image)
            {
                case MessageBoxImage.Information:
                    return CreateIcon(Brushes.Green, "ℹ️");
                case MessageBoxImage.Warning:
                    return CreateIcon(Brushes.Orange, "⚠️");
                case MessageBoxImage.Error:
                    return CreateIcon(Brushes.Red, "❌");
                case MessageBoxImage.Question:
                    return CreateIcon(Brushes.Purple, "❓");
                default:
                    return emptyControl;
            }
        }

        /// <summary>
        /// 构建图标（圆形背景+文字）
        /// </summary>
        private static Control CreateIcon(IBrush bgColor, string text)
        {
            var grid = new Grid
            {
                Width = 40,
                Height = 40
            };

            // 圆形背景
            grid.Children.Add(new Ellipse
            {
                Fill = bgColor,
                Width = 40,
                Height = 40
            });

            // 图标文字
            grid.Children.Add(new TextBlock
            {
                Text = text,
                FontSize = 20,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = Brushes.White
            });

            return grid;
        }

        /// <summary>
        /// 生成按钮集合（Avalonia版）
        /// </summary>
        private static List<Button> GetButtonSet(MessageBoxButton buttonType, Window window, TaskCompletionSource<MessageBoxResult> tcs)
        {
            var buttons = new List<Button>();

            // 通用按钮样式
            Action<Button, string, MessageBoxResult> createButton = (btn, text, result) =>
            {
                btn.Content = text;
                btn.Width = 80;
                btn.Height = 36;
                btn.CornerRadius = new CornerRadius(6);
                btn.Click += (s, e) =>
                {
                    // 先设置结果，再关闭窗口（Close 同步）
                    tcs.SetResult(result);
                    window.Close();
                };
            };

            switch (buttonType)
            {
                case MessageBoxButton.OK:
                    var okBtn = new Button { Background = Brushes.Blue, Foreground = Brushes.White };
                    createButton(okBtn, "确定", MessageBoxResult.OK);
                    buttons.Add(okBtn);
                    break;

                case MessageBoxButton.OKCancel:
                    var okBtn2 = new Button { Background = Brushes.Blue, Foreground = Brushes.White };
                    createButton(okBtn2, "确定", MessageBoxResult.OK);
                    buttons.Add(okBtn2);

                    var cancelBtn1 = new Button { Background = Brushes.Gray, Foreground = Brushes.White };
                    createButton(cancelBtn1, "取消", MessageBoxResult.Cancel);
                    buttons.Add(cancelBtn1);
                    break;

                case MessageBoxButton.YesNo:
                    var yesBtn = new Button { Background = Brushes.Green, Foreground = Brushes.White };
                    createButton(yesBtn, "是", MessageBoxResult.Yes);
                    buttons.Add(yesBtn);

                    var noBtn = new Button { Background = Brushes.Orange, Foreground = Brushes.White };
                    createButton(noBtn, "否", MessageBoxResult.No);
                    buttons.Add(noBtn);
                    break;

                case MessageBoxButton.YesNoCancel:
                    var yesBtn2 = new Button { Background = Brushes.Green, Foreground = Brushes.White };
                    createButton(yesBtn2, "是", MessageBoxResult.Yes);
                    buttons.Add(yesBtn2);

                    var noBtn2 = new Button { Background = Brushes.Orange, Foreground = Brushes.White };
                    createButton(noBtn2, "否", MessageBoxResult.No);
                    buttons.Add(noBtn2);

                    var cancelBtn2 = new Button { Background = Brushes.Gray, Foreground = Brushes.White };
                    createButton(cancelBtn2, "取消", MessageBoxResult.Cancel);
                    buttons.Add(cancelBtn2);
                    break;
            }

            return buttons;
        }

        #endregion

        #region 快捷方法（保持原有调用方式）

        public static Task<MessageBoxResult> ShowInfo(string text, string caption = "信息")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static Task<MessageBoxResult> ShowWarning(string text, string caption = "警告")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static Task<MessageBoxResult> ShowError(string text, string caption = "错误")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static Task<MessageBoxResult> ShowConfirm(string text, string caption = "确认")
        {
            return Show(text, caption, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }

        #endregion
    }
}