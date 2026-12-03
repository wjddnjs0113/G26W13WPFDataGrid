using System.Windows;

namespace G26W13WPFDataGrid;

public partial class MainWindow : Window {
    private readonly List<Gundam> gundams =
    [
        new("건담", "RX-78-2", "연방군"),
        new("자쿠 II", "MS-06", "지온군")
    ];

    public MainWindow() {
        InitializeComponent();
        GundamGrid.ItemsSource = gundams;
    }

    private void OnAdd(object sender, RoutedEventArgs e) {
        gundams.Add(new("건탱크", "RX-75-4", "연방군"));
        GundamGrid.Items.Refresh();
    }
}