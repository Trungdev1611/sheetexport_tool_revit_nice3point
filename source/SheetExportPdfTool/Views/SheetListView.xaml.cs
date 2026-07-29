using SheetExportPdfTool.ViewModels;

namespace SheetExportPdfTool.Views;

public partial class SheetListView
{
    public SheetListView(SheetListViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    /// <summary>Dùng cho TestApp (không có document Revit).</summary>
    public SheetListView() : this(new SheetListViewModel())
    {
    }
}
