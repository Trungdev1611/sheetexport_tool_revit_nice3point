using System.Windows;
using SheetExportPdfTool.ViewModels;

namespace SheetExportPdfTool.Views;

public partial class SheetExportView : Window
{
    public SheetExportView()
    {
        InitializeComponent();
        DataContext = new SheetExportViewModel();
    }
}