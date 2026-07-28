using System.Windows;

namespace SheetExportPdfTool.Views;

public partial class SelectSheetDialog : Window
{
    public SelectSheetDialog()
    {
        InitializeComponent();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}