using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace pr3.ViewModels
{
    public class ProductsViewModel : BaseViewModel
    {
        private ObservableCollection<Product> _items;
        private Product _selected;
        private string _search = "";

        public ObservableCollection<Product> Items { get => _items; set => Set(ref _items, value); }
        public Product Selected { get => _selected; set => Set(ref _selected, value); }
        public string Search
        {
            get => _search;
            set { Set(ref _search, value); Load(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        public ProductsViewModel()
        {
            LoadCommand = new RelayCommand(_ => Load());
            SaveCommand = new RelayCommand(_ => Save(), _ => Selected != null);
            DeleteCommand = new RelayCommand(_ => Delete(), _ => Selected != null);
            AddCommand = new RelayCommand(_ => Add());
            Load();
        }

        private void Load()
        {
            // Каждый запрос — новый короткоживущий DbContext
            using (var db = new ProdLogisticsDBEntities())
            {
                var list = db.Products
                             .Where(p => p.Name.Contains(Search) || p.Article.Contains(Search))
                             .OrderBy(p => p.Name)
                             .ToList();
                Items = new ObservableCollection<Product>(list);
            }
        }

        private void Add()
        {
            Items.Add(new Product
            {
                Article = "NEW",
                Name = "Новый продукт",
                Unit = "шт",
                IsActive = true
            });
        }

        private void Save()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                if (Selected.ProductId == 0)
                    db.Products.Add(Selected);
                else
                {
                    // Привязка объекта к новому контексту (важно для EF6)
                    db.Products.Attach(Selected);
                    db.Entry(Selected).State = System.Data.Entity.EntityState.Modified;
                }
                db.SaveChanges();
            }
            Load();
            MessageBox.Show("Сохранено");
        }

        private void Delete()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                var toDelete = db.Products.Find(Selected.ProductId);
                if (toDelete != null) { db.Products.Remove(toDelete); db.SaveChanges(); }
            }
            Load();
        }
    }
}