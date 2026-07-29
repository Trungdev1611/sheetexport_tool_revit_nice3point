using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using SheetExportPdfTool.ViewModels;
using SheetExportPdfTool.Views;

namespace SheetExportPdfTool.Commands;

/// <summary>
///     External command entry point.
/// </summary>
[UsedImplicitly]
[Transaction(TransactionMode.Manual)]
public class StartupCommand : ExternalCommand
{
    public override void Execute()
    {
        var document = Application.ActiveUIDocument?.Document;
        if (document is null)
        {
            TaskDialog.Show("Sheet Export", "Không có document nào đang mở.");
            return;
        }

        var viewModel = new SheetListViewModel(document);
        var view = new SheetListView(viewModel);
        view.ShowDialog();
    }
}
