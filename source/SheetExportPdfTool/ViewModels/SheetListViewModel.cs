using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using SheetExportPdfTool.Models;
namespace SheetExportPdfTool.ViewModels;

public partial class SheetListViewModel : ObservableObject
{

    [ObservableProperty]
    private ObservableCollection<SheetItem> _sheetList = new();

    [ObservableProperty]
    private int _totalSheetSelected = 0;

    //PROPERTY BÁO THAY ĐỔI GIAO DIỆN (Observable Property)
    // [Obs]

    public SheetListViewModel()
    {
        this.LoadSheetList();

    }

    private void LoadSheetList()
    {
        //hủy bỏ sự kiện cũ đã đăng kí trước đó
        foreach (var sheet in SheetList)
        {
            sheet.PropertyChanged -= SheetItem_PropertyChanged;
        }

        SheetList = new ObservableCollection<SheetItem> {
            new SheetItem { SheetNumber = "1", SheetName = "Sheet 1", ProjectName = "Project 1", Description = "Description 1" },
            new SheetItem { SheetNumber = "2", SheetName = "Sheet 2", ProjectName = "Project 2", Description = "Description 2" },
            new SheetItem { SheetNumber = "3", SheetName = "Sheet 3", ProjectName = "Project 3", Description = "Description 3" },
        };

        //đăng kí thêm sự kiện khi có thay đổi trong từng sheet item (cụ thể ở đây là thuộc tính IsSelected)
        foreach (var sheet in SheetList)
        {
            sheet.PropertyChanged += SheetItem_PropertyChanged; //thêm sự kiện khi có thay đổi trong từng sheet item (cụ thể ở đây là thuộc tính IsSelected)
        }

    }

    /*
    checkbox change => IsSelected thay đổi => PropertyChanged => SheetItem_PropertyChanged => TotalSheetSelected được tính toán lại
    */
    private void SheetItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SheetItem.IsSelected)) //nameof(SheetItem.IsSelected) là tên của thuộc tính IsSelected trong class SheetItem = "IsSelected" - ý là nếu IsSelected thay đổi 
        {
            //TotalSheetSelectec tự động được sinh ra bởi [ObservableProperty] ở _totalSheetSelected
            TotalSheetSelected = this.CalculateTotalSheetSelected();
        }
    }

    //hàm tính tổng số sheet đang được tick chọn
    private int CalculateTotalSheetSelected()
    {
        return this.SheetList.Count(sheet => sheet.IsSelected);
    }


    [RelayCommand]
    private void ExportSheetsToPdfCommand()
    {
        var listSheetIdSelected = this.SheetList.Where(sheet => sheet.IsSelected).Select(sheet => sheet.Id).ToList();
        if (listSheetIdSelected.Count > 0)
        {
            //Xuất PDF
            this.ExportPdf(listSheetIdSelected);
        }
        else
        {
            MessageBox.Show("Vui lòng chọn ít nhất 1 sheet để xuất PDF");
        }
    }


    [RelayCommand]
    private void ExportPdf(List<ElementId> listSheetIdSelected)
    {
        //Hiển thị Messagebox với 2 nút Yes/No
        MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xuất PDF không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            Document doc = Context.ActiveDocument;
            string outputFolder = @"C:\Users\Administrator\Desktop\ExportPdf";
            PDFExportOptions pdfOptions = new PDFExportOptions
            {
                FileName = "Combined_Sheets", // Tên file
                Combine = true,               // true = Gộp chung vào 1 file PDF, false = Tách lẻ từng sheet
                ExportQuality = PDFExportQualityType.DPI300, // Chất lượng in (DPI)
                PaperFormat = ExportPaperFormat.Default // Tự động nhận diện khổ giấy (A0, A1, A3...)
            };
            using (Transaction trans = new Transaction(doc, "Export PDF Sheets"))
            {
                trans.Start();

                // 4. Lệnh xuất PDF chính của Revit API (Từ Revit 2022+)
                doc.Export(outputFolder, listSheetIdSelected, pdfOptions);

                trans.Commit();

            }
        ;
            //Xuất PDF
            MessageBox.Show("Xuất PDF thành công");

        }
        else
        {
            //Không xuất PDF
            MessageBox.Show("Bạn đã hủy xuất PDF");
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        //hủy bỏ 
        foreach (var sheet in SheetList)
        {
            sheet.IsSelected = false;
        }
        this.TotalSheetSelected = 0;





    }
}