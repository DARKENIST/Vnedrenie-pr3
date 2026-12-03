using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class QualityDefectRow
    {
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        public string OperationName { get; set; }
        public DateTime DefectDate { get; set; }
        public string Description { get; set; }
        public int QuantityDefect { get; set; }
        public bool IsRework { get; set; }
    }

    public class QualityViewModel : BaseViewModel
    {
        private ObservableCollection<QualityDefectRow> _rows;
        public ObservableCollection<QualityDefectRow> Rows { get => _rows; set => Set(ref _rows, value); }

        public ICommand LoadCommand { get; }

        public QualityViewModel()
        {
            LoadCommand = new RelayCommand(_ => Load());
            Load();
        }

        private void Load()
        {
            using (var db = new ProdLogisticsDBEntities())
            {
                var data = db.QualityDefects
                    .Include("ProductionStage.ProductionOrder.Product")
                    .Include("ProductionStage.TechOperation")
                    .OrderByDescending(d => d.DefectDate)
                    .ToList()
                    .Select(d => new QualityDefectRow
                    {
                        OrderNumber = d.ProductionStage.ProductionOrder.OrderNumber,
                        ProductName = d.ProductionStage.ProductionOrder.Product.Name,
                        OperationName = d.ProductionStage.TechOperation.OperationName,
                        DefectDate = d.DefectDate,
                        Description = d.Description,
                        QuantityDefect = d.QuantityDefect,
                        IsRework = d.IsRework
                    })
                    .ToList();

                Rows = new ObservableCollection<QualityDefectRow>(data);
            }
        }
    }
}