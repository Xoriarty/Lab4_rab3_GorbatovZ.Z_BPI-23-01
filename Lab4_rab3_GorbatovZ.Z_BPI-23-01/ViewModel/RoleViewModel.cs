using Lab4_rab1_GorbatovZ.Z_BPI_23_01.Helper;
using Lab4_rab1_GorbatovZ.Z_BPI_23_01.Model;
using Lab4_rab1_GorbatovZ.Z_BPI_23_01.View;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using Newtonsoft.Json;
using System.Windows.Input;

namespace Lab4_rab1_GorbatovZ.Z_BPI_23_01.ViewModel
{
    public class RoleViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        public ObservableCollection<Role> ListRole { get; set; } = new ObservableCollection<Role>();
        readonly string path = @"../../DataModels/RoleData.json";

        private Role selectedRole;
        public Role SelectedRole
        {
            get { return selectedRole; }
            set
            {
                selectedRole = value;
                OnPropertyChanged(nameof(SelectedRole));
                EditRole.CanExecute(true);
            }
        }
        public string Error { get; set; }
        string _jsonRoles = String.Empty;

        public ICommand SaveRoleCommand { get; private set; }
        public ICommand CancelRoleCommand { get; private set; }

        private Role _editingRole;
        private Window _dialogWindow;

        public RoleViewModel()
        {
            ListRole = LoadRole();
            SaveRoleCommand = new RelayCommand(_ => SaveRoleDialog());
            CancelRoleCommand = new RelayCommand(_ => CancelRoleDialog());
        }
        public void InitializeRoleDialog(Role role, Window window)
        {
            _editingRole = role;
            _dialogWindow = window;
        }

        private void SaveRoleDialog()
        {
            if (string.IsNullOrWhiteSpace(_editingRole.NameRole))
            {
                MessageBox.Show("Введите наименование должности!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _dialogWindow.DialogResult = true;
            _dialogWindow.Close();
        }

        private void CancelRoleDialog()
        {
            _dialogWindow.DialogResult = false;
            _dialogWindow.Close();
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListRole)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }

        private RelayCommand addRole;
        public RelayCommand AddRole
        {
            get
            {
                if (addRole == null)
                {
                    addRole = new RelayCommand(obj =>
                    {
                        var newRole = new Role { Id = MaxId() + 1 };
                        var window = new WindowNewRole();

                        InitializeRoleDialog(newRole, window);
                        window.DataContext = this;
                        window.Title = "Новая должность";

                        if (window.ShowDialog() == true)
                        {
                            ListRole.Add(newRole);
                            SelectedRole = newRole;
                            SaveChanges(ListRole);
                        }
                    });
                }
                return addRole;
            }
        }

        private RelayCommand editRole;
        public RelayCommand EditRole
        {
            get
            {
                if (editRole == null)
                {
                    editRole = new RelayCommand(obj =>
                    {
                        if (SelectedRole == null) return;

                        var originalRole = SelectedRole;
                        var tempRole = originalRole.ShallowCopy();
                        var window = new WindowNewRole();

                        InitializeRoleDialog(tempRole, window);
                        window.DataContext = this;
                        window.Title = "Редактирование должности";

                        if (window.ShowDialog() == true)
                        {
                            originalRole.NameRole = tempRole.NameRole;
                            SaveChanges(ListRole);
                        }
                    }, (obj) => SelectedRole != null && ListRole.Count > 0);
                }
                return editRole;
            }
        }

        private RelayCommand deleteRole;
        public RelayCommand DeleteRole
        {
            get
            {
                return deleteRole ??
                (deleteRole = new RelayCommand(obj =>
                {
                    Role role = SelectedRole;
                    MessageBoxResult result = MessageBox.Show("Удалить данные по должности: " + role.NameRole,
                        "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.OK)
                    {
                        ListRole.Remove(role);
                        SaveChanges(ListRole);
                    }
                }, (obj) => SelectedRole != null && ListRole.Count > 0));
            }
        }

        public Role EditingRole => _editingRole;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Role> LoadRole()
        {
            _jsonRoles = File.ReadAllText(path);
            if (_jsonRoles != null)
            {
                ListRole = JsonConvert.DeserializeObject<ObservableCollection<Role>>(_jsonRoles);
                return ListRole;
            }
            else
            {
                return null;
            }
        }

        private void SaveChanges(ObservableCollection<Role> listRole)
        {
            string jsonRole = JsonConvert.SerializeObject(listRole);
            try
            {
                using (StreamWriter writer = File.CreateText(path))
                {
                    writer.Write(jsonRole);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла/n" + e.Message;
            }
        }
    }
}