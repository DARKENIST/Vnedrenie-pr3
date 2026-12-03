using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class ProductionOrdersViewModel : BaseViewModel
    {
        private ObservableCollection<ProductionOrder> _orders;
        private ObservableCollection<Product> _products;
        private ProductionOrder _selected;
        private Product _selectedProduct;
        private string _customer = "";
        private int _qty = 1;
        private DateTime _deadline = DateTime.Today.AddDays(30);

        public ObservableCollection<ProductionOrder> Orders { get => _orders; set => Set(ref _orders, value); }
        public ObservableCollection<Product> Products { get => _products; set => Set(ref _products, value); }

        public ProductionOrder Selected { get => _selected; set => Set(ref _selected, value); }
        public Product SelectedProduct { get => _selectedProduct; set => Set(ref _selectedProduct, value); }
        public string Customer { get => _customer; set => Set(ref _customer, value); }
        public int Qty { get => _qty; set => Set(ref _qty, value); }
        public DateTime Deadline { get => _deadline; set => Set(ref _deadline, value); }

        public ICommand CreateCommand { get; }
        public ICommand StatusWork { get; }
        public ICommand StatusQC { get; }
        public ICommand StatusShip { get; }

        public ProductionOrdersViewModel()
        {
            CreateCommand = new RelayCommand(_ => Create());
            StatusWork = new RelayCommand(_ => ChangeStatus("В работе"), _ => Selected != null);
            StatusQC = new RelayCommand(_ => ChangeStatus("На контроле качества"), _ => Selected != null);
            StatusShip = new RelayCommand(_ => ChangeStatus("Отгружен"), _ => Selected != null);
            Load();
        }

        private void Load()
        {
            using (var db = new ProdLogisticsDBEntities())
            {
                Orders = new ObservableCollection<ProductionOrder>(
                    db.ProductionOrders
                      .Include("Product")
                      .OrderByDescending(o => o.CreatedAt)
                      .ToList());
                Products = new ObservableCollection<Product>(
                    db.Products.Where(p => p.IsActive).ToList());
            }
        }

        private void Create()
        {
            if (SelectedProduct == null || string.IsNullOrWhiteSpace(Customer))
            { MessageBox.Show("Укажите клиента и продукт"); return; }

            using (var db = new ProdLogisticsDBEntities())
            {
                db.ProductionOrders.Add(new ProductionOrder
                {
                    OrderNumber = "PR-" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    CustomerName = Customer,
                    ProductId = SelectedProduct.ProductId,
                    Quantity = Qty,
                    Priority = 3,
                    Deadline = Deadline,
                    Status = "Запланирован",
                    CreatedAt = DateTime.Now
                });
                db.SaveChanges();
            }
            Load();
        }

        private void ChangeStatus(string newStatus)
        {
            if (Selected == null) return;
            try
            {
                using (var db = new ProdLogisticsDBEntities())
                {
                    db.Database.ExecuteSqlCommand(
                        "EXEC dbo.sp_ChangeProductionOrderStatus @id, @st",
                        new SqlParameter("@id", Selected.ProductionOrderId),
                        new SqlParameter("@st", newStatus));
                }
                Load();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}