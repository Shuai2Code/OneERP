using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace OneERP
{
    public partial class App : Application
    {
        private Window? _window;

    public static MainWindow? MainWindow { get; private set; }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Activate();
        }

        // 由 UI 线程（例如 LoginWindow 登录成功时）调用，安全创建并激活主窗口
        public void ShowMainWindow(string username)
        {
            _window = new MainWindow();
            // HomePage 构造签名保持不变：HomePage(string username, Action onLogout)
            _window.Content = new HomePage(username, () =>
            {
                // 当 HomePage 要求登出时，重新显示登录窗口
                var login = new LoginWindow();
                login.Activate();
                _window?.Close();
            });
            _window.Activate();
        }
    }
}
