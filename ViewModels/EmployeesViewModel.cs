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
    public class EmployeesViewModel : BaseViewModel
    {
        private ObservableCollection<Employee> _items;
        private Employee _selected;
        private string _search = "";

        public ObservableCollection<Employee> Items { get => _items; set => Set(ref _items, value); }
        public Employee Selected { get => _selected; set => Set(ref _selected, value); }
        public string Search
        {
            get => _search;
            set { Set(ref _search, value); Load(); }
        }

        public ICommand LoadCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand AddCommand { get; }

        public EmployeesViewModel()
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
                var list = db.Employees
                             .Where(e => e.FullName.Contains(Search) || e.TabNumber.Contains(Search))
                             .OrderBy(e => e.FullName)
                             .ToList();
                Items = new ObservableCollection<Employee>(list);
            }
        }

        private void Add()
        {
            Items.Add(new Employee
            {
                TabNumber = "NEW",
                FullName = "Новый сотрудник",
                Position = "Должность",
                Department = "Отдел",
                RateType = "Почасовая",
                RateAmount = 0,
                Status = "Работает"
            });
        }

        private void Save()
        {
            if (Selected == null) return;
            using (var db = new ProdLogisticsDBEntities())
            {
                if (Selected.EmployeeId == 0)
                    db.Employees.Add(Selected);
                else
                {
                    db.Employees.Attach(Selected);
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
                    var toDelete = db.Employees.Find(Selected.EmployeeId);
                    if (toDelete != null) { db.Employees.Remove(toDelete); db.SaveChanges(); }
                }
                Load();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }
    }
}