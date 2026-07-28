using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SheetExportPdfTool.Models;
using SheetExportPdfTool.Views;
using Autodesk.Revit.UI;
namespace SheetExportPdfTool.ViewModels;

public partial class SheetExportViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<SheetItem> _sheets = new();

    [ObservableProperty]
    private bool _isSelectAll;

    public SheetExportViewModel()
    {
        // Mock Data để test UI (Khi gắn Revit thật sẽ lấy qua FilteredElementCollector)
        LoadMockSheets();
    }

    private void LoadMockSheets()
    {
        Sheets = new ObservableCollection<SheetItem>
        {
            new() { SheetNumber = "A101", SheetName = "Mặt Bằng Tầng 1", IsSelected = false },
            new() { SheetNumber = "A102", SheetName = "Mặt Bằng Tầng 2", IsSelected = false },
            new() { SheetNumber = "A201", SheetName = "Mặt Đứng Trục A-D", IsSelected = false },
            new() { SheetNumber = "A301", SheetName = "Mặt Cắt 1-1", IsSelected = false }
        };
    }

    // Toggle Select All Checkbox
    partial void OnIsSelectAllChanged(bool value)
    {
        foreach (var sheet in Sheets)
        {
            sheet.IsSelected = value;
        }
    }

    // Command mở Dialog chọn Sheet riêng
    [RelayCommand]
    private void OpenSelectDialog()
    {
        var dialog = new SelectSheetDialog { DataContext = this };
        dialog.ShowDialog();
    }

    // Command In các Sheet đã chọn
    [RelayCommand]
    private void ExportSelectedSheets()
    {
        var selected = Sheets.Where(s => s.IsSelected).ToList();
        if (!selected.Any())
        {
            TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất 1 Sheet để in!");
            return;
        }

        string sheetList = string.Join("\n", selected.Select(s => s.DisplayName));
        TaskDialog.Show("Kết Quả In", $"Đang tiến hành in {selected.Count} Sheet:\n\n{sheetList}");
    }
}