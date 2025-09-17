using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;

namespace OneERP
{
    public sealed partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoadRememberedUser();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text;
            var password = PasswordBox.Password;
            var remember = RememberMeBox.IsChecked ?? false;

            //if (username == "admin" && password == "123456")
            //{
                var local = ApplicationData.Current.LocalSettings;
                if (remember)
                    local.Values["username"] = username;
                else
                    local.Values.Remove("username");

                var dialog = new ContentDialog
                {
                    Title = "登录成功",
                    Content = "欢迎，" + username + "！",
                    CloseButtonText = "确定",
                    XamlRoot = this.Content.XamlRoot
                };
                _ = dialog.ShowAsync();

                // 通知 App 创建主窗口并关闭登录窗口
                ((App)Application.Current).ShowMainWindow(username);
                this.Close();
            //}
            //else
            //{
            //    var dialog = new ContentDialog
            //    {
            //        Title = "登录失败",
            //        Content = "账号或密码错误！",
            //        CloseButtonText = "确定",
            //        XamlRoot = this.Content.XamlRoot
            //    };
            //    _ = dialog.ShowAsync();
            //}
        }

        private void ForgotButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ContentDialog
            {
                Title = "忘记密码",
                Content = "请联系管理员重置密码。",
                CloseButtonText = "确定",
                XamlRoot = this.Content.XamlRoot
            };
            _ = dialog.ShowAsync();
        }

        private void LoadRememberedUser()
        {
            var local = ApplicationData.Current.LocalSettings;
            if (local.Values.ContainsKey("username"))
            {
                UsernameBox.Text = local.Values["username"] as string;
                RememberMeBox.IsChecked = true;
            }
        }
    }
}
