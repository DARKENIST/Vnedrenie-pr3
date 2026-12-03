using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using pr3.Services;

namespace pr3.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;
        public object CurrentView { get => _currentView; set => Set(ref _currentView, value); }

        public string UserInfo =>
            $"{SessionService.Instance.FullName} · {string.Join(", ", SessionService.Instance.Roles)}";

        public ICommand OpenProducts { get; }
        public ICommand OpenMaterials { get; }
        public ICommand OpenSuppliers { get; }
        public ICommand OpenEmployees { get; }
        public ICommand OpenEquipment { get; }
        public ICommand OpenPurchases { get; }
        public ICommand OpenProduction { get; }
        public ICommand OpenQuality { get; }
        public ICommand OpenStock { get; }

        public MainViewModel()
        {
            OpenProducts = new RelayCommand(_ => CurrentView = new ProductsViewModel());
            OpenMaterials = new RelayCommand(_ => CurrentView = new MaterialsViewModel());
            OpenSuppliers = new RelayCommand(_ => CurrentView = new SuppliersViewModel());
            OpenEmployees = new RelayCommand(_ => CurrentView = new EmployeesViewModel());
            OpenEquipment = new RelayCommand(_ => CurrentView = new EquipmentViewModel());
            OpenPurchases = new RelayCommand(_ => CurrentView = new PurchaseOrdersViewModel());
            OpenProduction = new RelayCommand(_ => CurrentView = new ProductionOrdersViewModel());
            OpenQuality = new RelayCommand(_ => CurrentView = new QualityViewModel());
            OpenStock = new RelayCommand(_ => CurrentView = new StockViewModel());
        }
    }
}