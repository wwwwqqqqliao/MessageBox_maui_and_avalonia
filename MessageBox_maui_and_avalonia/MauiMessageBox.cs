using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MauiApp1
{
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

        #region 核心静态方法（和WPF保持一致的重载风格）

        /// <summary>
        /// 显示仅含提示文本的消息框（默认OK按钮、无图标）
        /// </summary>
        /// <param name="text">提示文本</param>
        /// <returns>用户点击的按钮结果</returns>
        public static Task<MessageBoxResult> Show(string text)
        {
            return Show(text, string.Empty, MessageBoxButton.OK, MessageBoxImage.None);
        }

        /// <summary>
        /// 显示含标题和提示文本的消息框（默认OK按钮、无图标）
        /// </summary>
        /// <param name="text">提示文本</param>
        /// <param name="caption">标题</param>
        /// <returns>用户点击的按钮结果</returns>
        public static Task<MessageBoxResult> Show(string text, string caption)
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.None);
        }

        /// <summary>
        /// 显示含标题、文本、指定按钮的消息框（默认无图标）
        /// </summary>
        /// <param name="text">提示文本</param>
        /// <param name="caption">标题</param>
        /// <param name="button">按钮类型</param>
        /// <returns>用户点击的按钮结果</returns>
        public static Task<MessageBoxResult> Show(string text, string caption, MessageBoxButton button)
        {
            return Show(text, caption, button, MessageBoxImage.None);
        }

        /// <summary>
        /// 显示完整配置的消息框（文本、标题、按钮、图标）
        /// </summary>
        /// <param name="text">提示文本</param>
        /// <param name="caption">标题</param>
        /// <param name="button">按钮类型</param>
        /// <param name="image">图标类型</param>
        /// <returns>用户点击的按钮结果</returns>
        public static async Task<MessageBoxResult> Show(string text, string caption, MessageBoxButton button, MessageBoxImage image)
        {
            // 获取当前页面（MAUI必须依附于页面显示弹窗）
            var currentPage = Application.Current?.MainPage;
            if (currentPage == null)
                throw new InvalidOperationException("当前无可用的MAUI页面上下文");

            // 先创建 popup（不要在初始化时引用 popup 自身）
            var popup = new ContentPage
            {
                BackgroundColor = Color.FromArgb("#80000000"), // 半透明背景
                Padding = new Thickness(20)
            };

            // 标题栏
            var titleLabel = new Label
            {
                Text = string.IsNullOrEmpty(caption) ? "提示" : caption,
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center
            };

            // 图标 + 文本区域
            var iconAndText = new HorizontalStackLayout
            {
                Spacing = 10,
                Children =
                {
                    GetIconImage(image),
                    new Label
                    {
                        Text = text,
                        FontSize = 16,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center,
                        MaxLines = 10,
                        LineBreakMode = LineBreakMode.WordWrap
                    }
                }
            };

            // 按钮容器（先创建为空的容器，稍后添加按钮）
            var buttonsLayout = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            // 创建 Frame 并把上面的部分添加到 VerticalStackLayout 中
            var frame = new Frame
            {
                CornerRadius = 10,
                BackgroundColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = 300,
                Content = new VerticalStackLayout
                {
                    Spacing = 15,
                    Padding = new Thickness(20),
                    Children =
                    {
                        titleLabel,
                        iconAndText,
                        buttonsLayout
                    }
                }
            };

            popup.Content = frame;

            // 显示弹窗并等待结果
            var tcs = new TaskCompletionSource<MessageBoxResult>();
            popup.BindingContext = tcs;

            // 现在安全地生成按钮并添加到 buttonsLayout（避免为只读 Children 赋值）
            var buttonList = GetButtonSet(button, popup);
            foreach (var btn in buttonList)
            {
                buttonsLayout.Children.Add(btn);
            }

            await currentPage.Navigation.PushModalAsync(popup);
            return await tcs.Task;
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 根据图标类型获取对应的图标控件
        /// </summary>
        private static View GetIconImage(MessageBoxImage image)
        {
            View icon = new BoxView { WidthRequest = 0, HeightRequest = 0 }; // 默认空控件

            switch (image)
            {
                case MessageBoxImage.Information:
                    icon = CreateIcon(Colors.Blue, "ℹ️");
                    break;
                case MessageBoxImage.Warning:
                    icon = CreateIcon(Colors.Orange, "⚠️");
                    break;
                case MessageBoxImage.Error:
                    icon = CreateIcon(Colors.Red, "❌");
                    break;
                case MessageBoxImage.Question:
                    icon = CreateIcon(Colors.Purple, "❓");
                    break;
            }

            return icon;
        }

        /// <summary>
        /// 创建图标控件
        /// </summary>
        private static View CreateIcon(Color bgColor, string text)
        {
            return new Grid
            {
                WidthRequest = 40,
                HeightRequest = 40,
                Children =
                {
                    new Ellipse
                    {
                        Fill = bgColor,
                        WidthRequest = 40,
                        HeightRequest = 40
                    },
                    new Label
                    {
                        Text = text,
                        FontSize = 20,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center,
                        TextColor = Colors.White
                    }
                }
            };
        }

        /// <summary>
        /// 根据按钮类型生成对应的按钮集合
        /// </summary>
        private static List<Button> GetButtonSet(MessageBoxButton buttonType, ContentPage popup)
        {
            var buttons = new List<Button>();
            var tcs = (TaskCompletionSource<MessageBoxResult>)popup.BindingContext;

            // 通用按钮样式
            Action<Button, string, MessageBoxResult> createButton = (btn, text, result) =>
            {
                btn.Text = text;
                btn.WidthRequest = 80;
                btn.HeightRequest = 36;
                btn.CornerRadius = 6;
                btn.Clicked += async (s, e) =>
                {
                    tcs.SetResult(result);
                    await popup.Navigation.PopModalAsync();
                };
            };

            // 根据按钮类型创建对应按钮
            switch (buttonType)
            {
                case MessageBoxButton.OK:
                    var okBtn = new Button { BackgroundColor = Colors.Blue, TextColor = Colors.White };
                    createButton(okBtn, "确定", MessageBoxResult.OK);
                    buttons.Add(okBtn);
                    break;

                case MessageBoxButton.OKCancel:
                    var okBtn2 = new Button { BackgroundColor = Colors.Blue, TextColor = Colors.White };
                    createButton(okBtn2, "确定", MessageBoxResult.OK);
                    buttons.Add(okBtn2);

                    var cancelBtn1 = new Button { BackgroundColor = Colors.Gray, TextColor = Colors.White };
                    createButton(cancelBtn1, "取消", MessageBoxResult.Cancel);
                    buttons.Add(cancelBtn1);
                    break;

                case MessageBoxButton.YesNo:
                    var yesBtn = new Button { BackgroundColor = Colors.Green, TextColor = Colors.White };
                    createButton(yesBtn, "是", MessageBoxResult.Yes);
                    buttons.Add(yesBtn);

                    var noBtn = new Button { BackgroundColor = Colors.Orange, TextColor = Colors.White };
                    createButton(noBtn, "否", MessageBoxResult.No);
                    buttons.Add(noBtn);
                    break;

                case MessageBoxButton.YesNoCancel:
                    var yesBtn2 = new Button { BackgroundColor = Colors.Green, TextColor = Colors.White };
                    createButton(yesBtn2, "是", MessageBoxResult.Yes);
                    buttons.Add(yesBtn2);

                    var noBtn2 = new Button { BackgroundColor = Colors.Orange, TextColor = Colors.White };
                    createButton(noBtn2, "否", MessageBoxResult.No);
                    buttons.Add(noBtn2);

                    var cancelBtn2 = new Button { BackgroundColor = Colors.Gray, TextColor = Colors.White };
                    createButton(cancelBtn2, "取消", MessageBoxResult.Cancel);
                    buttons.Add(cancelBtn2);
                    break;
            }

            return buttons;
        }

        #endregion

        #region 快捷方法（简化调用）

        /// <summary>
        /// 快捷显示信息提示框
        /// </summary>
        public static Task<MessageBoxResult> ShowInfo(string text, string caption = "信息")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 快捷显示警告提示框
        /// </summary>
        public static Task<MessageBoxResult> ShowWarning(string text, string caption = "警告")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>
        /// 快捷显示错误提示框
        /// </summary>
        public static Task<MessageBoxResult> ShowError(string text, string caption = "错误")
        {
            return Show(text, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// 快捷显示确认对话框
        /// </summary>
        public static Task<MessageBoxResult> ShowConfirm(string text, string caption = "确认")
        {
            return Show(text, caption, MessageBoxButton.YesNo, MessageBoxImage.Question);
        }

        #endregion
    }
}
