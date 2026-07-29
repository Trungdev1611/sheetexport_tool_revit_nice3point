using CommunityToolkit.Mvvm.ComponentModel;

namespace SheetExportPdfTool.Models;

public partial class SheetItem : ObservableObject
{
    public ElementId Id { get; set; } = ElementId.InvalidElementId;
    public string SheetNumber { get; set; } = string.Empty; //kí hiệu sheet
    public string SheetName { get; set; } = string.Empty; //tên sheet

    [ObservableProperty]
    private bool _isSelected;

    public string DisplayName => $"{SheetNumber} - {SheetName}";

    public string ProjectName { get; set; } = string.Empty; //tên dự án
    public string Description { get; set; } = string.Empty; //mô tả

    
}
