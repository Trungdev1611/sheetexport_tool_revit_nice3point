using System;
using System.Windows;
using SheetExportPdfTool.Views;

namespace SheetExportPdfTool;

public class TestApp
{
    [System.STAThread]
    public static void Main()
    {
        var app = new System.Windows.Application();
        // Mở thẳng View chính để test
        var window = new SheetExportView();
        app.Run(window);
    }
}