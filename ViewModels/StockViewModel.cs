using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class StockRow
    {
        public string WarehouseName { get; set; }
        public string MaterialName { get; set; }
        public decimal Quantity { get; set; }
        public decimal MinStock { get; set; }
        public string AlertStatus { get; set; }
    }

    public class StockViewModel : BaseViewModel
    {
        private ObservableCollection<StockRow> _rows;
        public ObservableCollection<StockRow> Rows { get => _rows; set => Set(ref _rows, value); }

        public ICommand LoadCommand { get; }

        public StockViewModel()
        {
            LoadCommand = new RelayCommand(_ => Load());
            Load();
        }

        private void Load()
        {
            using (var db = new ProdLogisticsDBEntities())
            {
                var data = db.StockBalances
                    .Include("Warehouse")
                    .Include("Material")
                    .OrderBy(s => s.Warehouse.Name)
                    .ThenBy(s => s.Material.Name)
                    .ToList()
                    .Select(s => new StockRow
                    {
                        WarehouseName = s.Warehouse.Name,
                        MaterialName = s.Material.Name,
                        Quantity = s.Quantity,
                        MinStock = s.Material.MinStock,
                        AlertStatus = s.Quantity < s.Material.MinStock ? "Ниже минимума" : "OK"
                    })
                    .ToList();

                Rows = new ObservableCollection<StockRow>(data);
            }
        }
    }
}