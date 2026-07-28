using CommunityToolkit.Mvvm.ComponentModel;

namespace SheetExportPdfTool.Models;

public partial class SheetItem : ObservableObject
{
    public string SheetNumber { get; set; } = string.Empty;
    public string SheetName { get; set; } = string.Empty;

    [ObservableProperty]
    private bool _isSelected;

    public string DisplayName => $"{SheetNumber} - {SheetName}";
}