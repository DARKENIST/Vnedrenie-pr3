using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class EquipmentViewModel : BaseViewModel
    {
        private ObservableCollection<Equipment> _items;
        private Equipment _selected;
        private string _search = "";

        public ObservableCollection<Equipment> Items { get => _items; set => Set(ref _items, value); }
        public Equipment Selected { get => _selected; set => Set(ref _selected, value); }
        public string Search
        {
            get => _search;
            set { Set(ref _search, value); Load(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        public EquipmentViewModel()
        {
            LoadCommand = new RelayCommand(_ => Load());
            SaveCommand = new RelayCommand(_ => Save(), _ => Selected != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
            AddCommand = new RelayCommand(_ => Add());
            Load();
        }

        private void Load()
        {
            using (var db = new ProdLogisticsDBEntities())
            {
                var list = db.Set<Equipment>()
                             .Where(e => e.Model.Contains(Search) || e.InventoryNo.Contains(Search))
                             .OrderBy(e => e.Model)
                             .ToList();
                Items = new ObservableCollection<Equipment>(list);
            }
        }

        private void Add()
        {
            Items.Add(new Equipment
            {
                InventoryNo = "INV-NEW",
                Model = "Новая модель",
                EquipmentType = "Тип",
                CommissionDate = DateTime.Today,
                Status = "В работе",
                MaintenanceSchedule = "Каждые 6 месяцев"
            });
        }

        private void Save()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                if (Selected.EquipmentId == 0)
                    db.Set<Equipment>().Add(Selected);
                else
                {
                    db.Set<Equipment>().Attach(Selected);
                    db.Entry(Selected).State = EntityState.Modified;
                }
                db.SaveChanges();
            }
            Load();
            MessageBox.Show("Сохранено");
        }

        private void Delete()
        {
            if (Selected == null) return;
            try
            {
                using (var db = new ProdLogisticsDBEntities())
                {
                    var toDelete = db.Set<Equipment>().Find(Selected.EquipmentId);
                    if (toDelete != null) { db.Set<Equipment>().Remove(toDelete); db.SaveChanges(); }
                }
                Load();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }
    }
}