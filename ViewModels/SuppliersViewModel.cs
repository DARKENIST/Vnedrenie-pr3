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
    public class SuppliersViewModel : BaseViewModel
    {
        private ObservableCollection<Supplier> _items;
        private Supplier _selected;
        private string _search = "";

        public ObservableCollection<Supplier> Items { get => _items; set => Set(ref _items, value); }
        public Supplier Selected { get => _selected; set => Set(ref _selected, value); }
        public string Search
        {
            get => _search;
            set { Set(ref _search, value); Load(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        public SuppliersViewModel()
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
                var list = db.Suppliers
                             .Where(s => s.Name.Contains(Search) || s.INN.Contains(Search))
                             .OrderBy(s => s.Name)
                             .ToList();
                Items = new ObservableCollection<Supplier>(list);
            }
        }

        private void Add()
        {
            Items.Add(new Supplier
            {
                INN = "0000000000",
                Name = "Новый поставщик",
                ReliabilityRating = 0,
                PaymentTerms = ""
            });
        }

        private void Save()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                if (Selected.SupplierId == 0)
                    db.Suppliers.Add(Selected);
                else
                {
                    db.Suppliers.Attach(Selected);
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
                    var toDelete = db.Suppliers.Find(Selected.SupplierId);
                    if (toDelete != null) { db.Suppliers.Remove(toDelete); db.SaveChanges(); }
                }
                Load();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }
    }
}