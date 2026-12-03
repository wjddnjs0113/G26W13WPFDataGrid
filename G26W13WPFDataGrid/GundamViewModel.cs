using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W13WPFDataGrid;

public partial class GundamViewModel(Func<Gundam?> showDialog) : ObservableObject {
    [ObservableProperty]
    private ObservableCollection<Gundam> _gundams =
    [
        new("건담", "RX-78-2", "연방군"),
        new("자쿠 II", "MS-06", "지온군")
    ];

    [RelayCommand]
    private void Add() {
        if (showDialog() is { } item) Gundams.Add(item);
    }
}