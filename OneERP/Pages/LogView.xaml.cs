using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace OneERP.Pages
{
  public sealed partial class LogView : Page
  {
    public LogView()
    {
      this.InitializeComponent();
      LoadLogs();
    }

    private void LoadLogs()
    {
      var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "log.json");
      if (File.Exists(path))
      {
        var json = File.ReadAllText(path);
        var logs = JsonSerializer.Deserialize<List<LogItem>>(json);
        LogListView.ItemsSource = logs;
      }
    }
  }

  public class LogItem
  {
    public string? timestamp { get; set; }
    public string? user { get; set; }
    public string? action { get; set; }
    public string? detail { get; set; }
  }
}
