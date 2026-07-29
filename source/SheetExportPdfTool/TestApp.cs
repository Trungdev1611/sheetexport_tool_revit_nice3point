using System;
using System.IO;
using System.Reflection;
using SheetExportPdfTool.ViewModels;

namespace SheetExportPdfTool;

public class TestApp
{
    private const string RevitInstallPath = @"C:\Program Files\Autodesk\Revit 2027";

    [STAThread]
    public static void Main()
    {
        // TestApp chạy ngoài process Revit → DLL RevitAPI không nằm cạnh exe.
        // Resolve tạm từ thư mục cài Revit (chỉ phục vụ test UI).
        AppDomain.CurrentDomain.AssemblyResolve += ResolveRevitAssemblies;

        var app = new System.Windows.Application();
        var viewModel = new SheetListViewModel();
        viewModel.LoadSheetDefault();
        var window = new Views.SheetListView { DataContext = viewModel };
        app.Run(window);
    }

    private static Assembly? ResolveRevitAssemblies(object? sender, ResolveEventArgs args)
    {
        var assemblyName = new AssemblyName(args.Name).Name;
        if (assemblyName is null)
        {
            return null;
        }

        var candidate = Path.Combine(RevitInstallPath, assemblyName + ".dll");
        return File.Exists(candidate) ? Assembly.LoadFrom(candidate) : null;
    }
}
