using System;
using System.Collections.ObjectModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using OneERP.Models;
using OneERP.Pages; //  OneERP.Views 命名空间下

namespace OneERP
{
    public sealed partial class HomePage : Page
    {
        public ObservableCollection<InventoryItem> Items { get; } = new();
        private ContentControl? MainContentControl;
        private readonly Action _onLogoutAction;

        public HomePage(string username, Action? onLogout = null)
        {
            InitializeComponent();
            _onLogoutAction = onLogout;

            // 欢迎语和用户名显示
            if (this.FindName("WelcomeTextBlock") is TextBlock welcomeTextBlock)
            {
                welcomeTextBlock.Text =
                    $"欢迎，{(string.IsNullOrEmpty(username) ? "用户" : username)}！";
            }

            if (this.FindName("UserNameTextBlock") is TextBlock UserNameTextBlock)
            {
                UserNameTextBlock.Text =
                    $"欢迎，{(string.IsNullOrEmpty(username) ? "用户" : username)}！";
            }

            // 示例数据
            var sample = new[]
            {
                new InventoryItem { Name = "鼠标", Quantity = 120 },
                new InventoryItem { Name = "键盘", Quantity = 60 },
                new InventoryItem { Name = "显示器", Quantity = 20 },
                new InventoryItem { Name = "主机", Quantity = 8 },
                new InventoryItem { Name = "包装箱", Quantity = 200 },
            };
            int max = 0;
            foreach (var item in sample)
            {
                if (item.Quantity > max)
                    max = item.Quantity;
            }
            const double chartMaxHeight = 200;
            foreach (var item in sample)
            {
                item.BarHeight = max > 0 ? (item.Quantity / (double)max) * chartMaxHeight : 0;
                Items.Add(item);
            }

            // 获取 DynamicContentControl 的引用
            MainContentControl = this.FindName("DynamicContentControl") as ContentControl;
        }

        private void goToHomePage_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                // 显示 HomeView 的内容
                MainContentControl.Content = new HomeView();
            }
        }

        private void goToProduct_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                MainContentControl.Content = new TextBlock { Text = "产品管理页面内容" };
            }
        }

        private void goToInventory_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                MainContentControl.Content = new TextBlock { Text = "库存管理页面内容" };
            }
        }

        private void goToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                MainContentControl.Content = new TextBlock { Text = "订单管理页面内容" };
            }
        }

        private void goToUser_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                MainContentControl.Content = new TextBlock { Text = "用户管理页面内容" };
            }
        }

        private void goToSettings_Click(object sender, RoutedEventArgs e)
        {
            if (MainContentControl != null)
            {
                MainContentControl.Content = new TextBlock { Text = "系统设置页面内容" };
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            _onLogoutAction?.Invoke();
        }
    }
}
