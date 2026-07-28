using SheetExportPdfTool.ViewModels;

namespace SheetExportPdfTool.Views;

public partial class SheetListView {
    public SheetListView() {
        InitializeComponent();

        this.DataContext = new SheetListViewModel();
    }
}