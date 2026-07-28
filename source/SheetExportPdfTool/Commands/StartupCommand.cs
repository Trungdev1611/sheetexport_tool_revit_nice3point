using Autodesk.Revit.Attributes;
using SheetExportPdfTool.Views;
using Nice3point.Revit.Toolkit.External;
using SheetExportPdfTool.ViewModels;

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
        // var viewModel = new SheetExportPdfToolViewModel();
        // var view = new SheetExportPdfToolView(viewModel);
        // view.ShowDialog();
        var window = new SheetExportView();
        window.ShowDialog();
    }
}