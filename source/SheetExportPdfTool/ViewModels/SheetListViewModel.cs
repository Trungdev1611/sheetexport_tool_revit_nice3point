using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using SheetExportPdfTool.Models;

namespace SheetExportPdfTool.ViewModels;

public partial class SheetListViewModel : ObservableObject
{
    private readonly Document? _document;

    [ObservableProperty]
    private ObservableCollection<SheetItem> _sheetList = new();

    [ObservableProperty]
    private ObservableCollection<SheetItem> _filteredSheetList = new();

    [ObservableProperty]
    private int _totalSheetSelected = 0;

    [ObservableProperty]
    private string _searchText = string.Empty;
    
    [ObservableProperty]
    private bool _isCheckAllFilter = false;

    partial void OnSearchTextChanged(string value) //hàm này sẽ tự được mvvm sinh ra theo công thức On[PropertyName]Changed(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return;
        }
        else
        {
            var filtered = _sheetList.Where(sheet => sheet.DisplayName.Contains(value));
            this.FilteredSheetList = new ObservableCollection<SheetItem>(filtered);

        }
    }

    //PROPERTY BÁO THAY ĐỔI GIAO DIỆN (Observable Property)
    // [Obs]

    public SheetListViewModel(Document? document = null)
    {
        _document = document;

        // Chạy từ Revit (StartupCommand): có Document → nạp sheet thật ngay khi tạo ViewModel.
        // Chạy từ TestApp: document = null → bỏ qua; TestApp sẽ gọi LoadSheetDefault() để test UI.
        if (_document != null)
        {
            LoadSheetFromRevit();
        }
    }


    public ObservableCollection<SheetItem> LoadSheetFromRevit()
    {
        var items = new ObservableCollection<SheetItem>();
        if (_document != null)
        {
            var projectName = _document.ProjectInformation?.Name ?? string.Empty;

            //Lấy danh sách sheet thật từ document Revit (ViewSheet)
            var sheets = new FilteredElementCollector(_document)
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .Where(sheet => !sheet.IsTemplate)
                .OrderBy(sheet => sheet.SheetNumber, StringComparer.OrdinalIgnoreCase)
                .Select(sheet => new SheetItem
                {
                    Id = sheet.Id,
                    SheetNumber = sheet.SheetNumber,
                    SheetName = sheet.Name,
                    ProjectName = projectName,
                    Description = sheet.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString()
                                  ?? string.Empty
                });

            return sheets as ObservableCollection<SheetItem>;


        }

        UpdateEventInSheets(items);
        return items;
    }


    public void UpdateEventInSheets( ObservableCollection<SheetItem> sheetItems )
    {
        //hủy bỏ sự kiện cũ đã đăng kí trước đó
        foreach (var sheet in sheetItems)
        {
            sheet.PropertyChanged -= SheetItem_PropertyChanged;
        }

        SheetList.Clear();
        FilteredSheetList.Clear();
        //đăng kí thêm sự kiện khi có thay đổi trong từng sheet item (cụ thể ở đây là thuộc tính IsSelected)
        foreach (var sheet in sheetItems)
        {
            sheet.PropertyChanged += SheetItem_PropertyChanged; //thêm sự kiện khi có thay đổi trong từng sheet item (cụ thể ở đây là thuộc tính IsSelected)
            SheetList.Add(sheet);
            FilteredSheetList.Add(sheet);
        }
        TotalSheetSelected = this.CalculateTotalSheetSelected();
       
    }




    public ObservableCollection<SheetItem> LoadSheetDefault()
    {
        //Chạy WPF thuần (TestApp) — không có document Revit → dùng list mặc định để test UI
      var  items = new ObservableCollection<SheetItem>
        {
            new SheetItem { SheetNumber = "1", SheetName = "Sheet 1", ProjectName = "Project 1", Description = "Description 1" },
            new SheetItem { SheetNumber = "2", SheetName = "Sheet 2", ProjectName = "Project 2", Description = "Description 2" },
            new SheetItem { SheetNumber = "3", SheetName = "Sheet 3", ProjectName = "Project 3", Description = "Description 3" },
        };
        UpdateEventInSheets(items);
        return items;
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
    private void ExportSheetsToPdf()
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

    private void ExportPdf(List<ElementId> listSheetIdSelected)
    {
        if (_document == null)
        {
            MessageBox.Show("Không có document Revit đang mở. Hãy chạy add-in trong Revit.", "Lỗi",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        //Hiển thị Messagebox với 2 nút Yes/No
        MessageBoxResult result = MessageBox.Show("Bạn có chắc chắn muốn xuất PDF không?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            var outputFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RevitPdfExport");
            Directory.CreateDirectory(outputFolder);

            PDFExportOptions pdfOptions = new PDFExportOptions
            {
                FileName = "Combined_Sheets", // Tên file
                Combine = true,               // true = Gộp chung vào 1 file PDF, false = Tách lẻ từng sheet
                ExportQuality = PDFExportQualityType.DPI300, // Chất lượng in (DPI)
                PaperFormat = ExportPaperFormat.Default // Tự động nhận diện khổ giấy (A0, A1, A3...)
            };

            try
            {
                // Export PDF không cần Transaction
                // 4. Lệnh xuất PDF chính của Revit API (Từ Revit 2022+)
                var exported = _document.Export(outputFolder, listSheetIdSelected, pdfOptions);
                if (exported)
                {
                    //Xuất PDF
                    MessageBox.Show($"Xuất PDF thành công.\nThư mục: {outputFolder}", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Xuất PDF thất bại. Kiểm tra sheet đã chọn và quyền ghi thư mục.", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất PDF:\n{ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

    [RelayCommand]
    public void SelectAllItemFilterToPrint()
    {
        foreach (var sheetItem in FilteredSheetList)
        {
            sheetItem.IsSelected = IsCheckAllFilter?  false :  true;
        }

        this.IsCheckAllFilter = !this.IsCheckAllFilter;

        this.TotalSheetSelected = FilteredSheetList.Count(item => item.IsSelected);
    }
}
