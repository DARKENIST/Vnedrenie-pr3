using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace pr3.ViewModels
{
    public class MaterialsViewModel : BaseViewModel
    {
        private ObservableCollection<Material> _items;
        private Material _selected;
        private string _search = "";

        public ObservableCollection<Material> Items { get => _items; set => Set(ref _items, value); }
        public Material Selected { get => _selected; set => Set(ref _selected, value); }
        public string Search
        {
            get => _search;
            set { Set(ref _search, value); Load(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        public MaterialsViewModel()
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
                var list = db.Materials
                             .Where(m => m.Name.Contains(Search) || m.Code.Contains(Search))
                             .OrderBy(m => m.Name)
                             .ToList();
                Items = new ObservableCollection<Material>(list);
            }
        }

        private void Add()
        {
            Items.Add(new Material
            {
                Code = "NEW",
                Name = "Новый материал",
                MaterialType = "Сырьё",
                Unit = "шт",
                MinStock = 0,
                MarketPrice = 0
            });
        }

        private void Save()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                if (Selected.MaterialId == 0)
                    db.Materials.Add(Selected);
                else
                {
                    db.Materials.Attach(Selected);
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
                    var toDelete = db.Materials.Find(Selected.MaterialId);
                    if (toDelete != null) { db.Materials.Remove(toDelete); db.SaveChanges(); }
                }
                Load();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }
    }
}