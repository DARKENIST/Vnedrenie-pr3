using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace pr3.ViewModels
{
    public class PurchaseOrdersViewModel : BaseViewModel
    {
        private ObservableCollection<PurchaseOrder> _orders;
        private ObservableCollection<Supplier> _suppliers;
        private ObservableCollection<Warehouse> _warehouses;
        private ObservableCollection<Material> _materials;
        private PurchaseOrder _selectedOrder;
        private Supplier _selectedSupplier;
        private Warehouse _selectedWarehouse;
        private Material _selectedMaterial;

        public ObservableCollection<PurchaseOrder> Orders { get => _orders; set => Set(ref _orders, value); }
        public ObservableCollection<Supplier> Suppliers { get => _suppliers; set => Set(ref _suppliers, value); }
        public ObservableCollection<Warehouse> Warehouses { get => _warehouses; set => Set(ref _warehouses, value); }
        public ObservableCollection<Material> Materials { get => _materials; set => Set(ref _materials, value); }

        public PurchaseOrder SelectedOrder { get => _selectedOrder; set => Set(ref _selectedOrder, value); }
        public Supplier SelectedSupplier { get => _selectedSupplier; set => Set(ref _selectedSupplier, value); }
        public Warehouse SelectedWarehouse { get => _selectedWarehouse; set => Set(ref _selectedWarehouse, value); }
        public Material SelectedMaterial { get => _selectedMaterial; set => Set(ref _selectedMaterial, value); }

        public ICommand CreateOrderCommand { get; }
        public ICommand ReceiveCommand { get; }

        public PurchaseOrdersViewModel()
        {
            CreateOrderCommand = new RelayCommand(_ => CreateOrder());
            ReceiveCommand = new RelayCommand(_ => Receive());
            Load();
        }

        private void Load()
        {
            using (var db = new ProdLogisticsDBEntities())
            {
                Orders = new ObservableCollection<PurchaseOrder>(
                    db.PurchaseOrders.Include("Supplier").OrderByDescending(o => o.OrderDate).ToList());
                Suppliers = new ObservableCollection<Supplier>(db.Suppliers.ToList());
                Warehouses = new ObservableCollection<Warehouse>(db.Warehouses.ToList());
                Materials = new ObservableCollection<Material>(db.Materials.ToList());
            }
        }

        private void CreateOrder()
        {
            if (SelectedSupplier == null || SelectedMaterial == null)
            { MessageBox.Show("Выберите поставщика и материал"); return; }

            using (var db = new ProdLogisticsDBEntities())
            {
                var order = new PurchaseOrder
                {
                    OrderNumber = "PO-" + DateTime.Now.ToString("yyyyMMddHHmmssfff"),
                    SupplierId = SelectedSupplier.SupplierId,
                    OrderDate = DateTime.Today,
                    Status = "Создан"
                };
                db.PurchaseOrders.Add(order);
                db.SaveChanges();

                db.PurchaseOrderLines.Add(new PurchaseOrderLine
                {
                    PurchaseOrderId = order.PurchaseOrderId,
                    MaterialId = SelectedMaterial.MaterialId,
                    Quantity = 10,
                    Price = SelectedMaterial.MarketPrice
                });
                db.SaveChanges();
            }
            Load();
        }

        private void Receive()
        {
            if (SelectedOrder == null || SelectedWarehouse == null || SelectedMaterial == null)
            { MessageBox.Show("Выберите заказ, склад и материал"); return; }

            try
            {
                using (var db = new ProdLogisticsDBEntities())
                {
                    // Вызов хранимой процедуры через ADO.NET поверх EDM-соединения
                    db.Database.ExecuteSqlCommand(
                        "EXEC dbo.sp_ReceivePurchaseOrder @po, @wh, @mat, @good, @defect",
                        new SqlParameter("@po", SelectedOrder.PurchaseOrderId),
                        new SqlParameter("@wh", SelectedWarehouse.WarehouseId),
                        new SqlParameter("@mat", SelectedMaterial.MaterialId),
                        new SqlParameter("@good", 5m),
                        new SqlParameter("@defect", 1m));
                }
                MessageBox.Show("Приёмка выполнена");
                Load();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}