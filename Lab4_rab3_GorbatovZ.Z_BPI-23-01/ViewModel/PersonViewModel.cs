using Lab4_rab1_GorbatovZ.Z_BPI_23_01.Helper;
using Lab4_rab1_GorbatovZ.Z_BPI_23_01.Model;
using Lab4_rab1_GorbatovZ.Z_BPI_23_01.View;
using Newtonsoft.Json;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace Lab4_rab1_GorbatovZ.Z_BPI_23_01.ViewModel
{
    public class PersonViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        readonly string path = @"../../DataModels/PersonData.json";

        public ObservableCollection<Person> ListPerson { get; set; } = new ObservableCollection<Person>();
        public ObservableCollection<PersonDPO> ListPersonDpo { get; set; } = new ObservableCollection<PersonDPO>();

        private PersonDPO selectedPersonDpo;
        public PersonDPO SelectedPersonDpo
        {
            get { return selectedPersonDpo; }
            set
            {
                selectedPersonDpo = value;
                OnPropertyChanged(nameof(SelectedPersonDpo));
            }
        }
        public string Error { get; set; }
        string _jsonPersons = String.Empty;
        public ObservableCollection<PersonDPO> Persons
        {
            get => ListPersonDpo;
            set
            {
                ListPersonDpo = value;
                OnPropertyChanged(nameof(Persons));
            }
        }
        public ICommand SavePersonCommand { get; private set; }
        public ICommand CancelPersonCommand { get; private set; }

        private PersonDPO _editingPerson;
        private Window _dialogWindow;
        private ObservableCollection<Role> _availableRoles;

        public PersonViewModel()
        {
            ListPerson = LoadPerson();
            ListPersonDpo = GetListPersonDpo();

            SavePersonCommand = new RelayCommand(_ => SavePersonDialog());
            CancelPersonCommand = new RelayCommand(_ => CancelPersonDialog());
        }

        public void InitializePersonDialog(PersonDPO person, ObservableCollection<Role> roles, Window window)
        {
            _editingPerson = person;
            _availableRoles = roles;
            _dialogWindow = window;
        }

        private void SavePersonDialog()
        {
            if (string.IsNullOrWhiteSpace(_editingPerson.FirstName) ||
                string.IsNullOrWhiteSpace(_editingPerson.LastName))
            {
                MessageBox.Show("Некорректно заполненные поля", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _dialogWindow.DialogResult = true;
            _dialogWindow.Close();
        }

        private void CancelPersonDialog()
        {
            _dialogWindow.DialogResult = false;
            _dialogWindow.Close();
        }

        public ObservableCollection<PersonDPO> GetListPersonDpo()
        {
            ListPersonDpo.Clear();
            foreach (var person in ListPerson)
            {
                var p = new PersonDPO();
                p = p.CopyFromPerson(person);
                ListPersonDpo.Add(p);
            }
            return ListPersonDpo;
        }

        public int MaxId()
        {
            int max = 0;
            foreach (var r in ListPerson)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }

        private RelayCommand addPerson;
        public RelayCommand AddPerson
        {
            get
            {
                if (addPerson == null)
                {
                    addPerson = new RelayCommand(obj =>
                    {
                        var maxIdPerson = MaxId() + 1;
                        var newPersonDpo = new PersonDPO
                        {
                            Id = maxIdPerson,
                            Birthday = DateTime.Today.Date.ToString("dd/MM/yyyy")
                        };

                        var roleVm = new RoleViewModel();
                        var window = new WindowNewEmployee();

                        InitializePersonDialog(newPersonDpo, roleVm.ListRole, window);
                        window.DataContext = this;
                        window.Title = "Новый сотрудник";

                        if (window.ShowDialog() == true)
                        {
                            var roleId = 1;
                            foreach (var role in roleVm.ListRole)
                            {
                                if (role.NameRole == newPersonDpo.RoleName)
                                {
                                    roleId = role.Id;
                                    break;
                                }
                            }

                            ListPersonDpo.Add(newPersonDpo);
                            ListPerson.Add(new Person
                            {
                                Id = newPersonDpo.Id,
                                FirstName = newPersonDpo.FirstName,
                                LastName = newPersonDpo.LastName,
                                Birthday = newPersonDpo.Birthday,
                                RoleId = roleId
                            });
                            try
                            {
                                SaveChanges(ListPerson);
                            }
                            catch (IOException e)
                            {
                                Error = "Ошибка добавления данных в json файл\n" + e.Message;
                            }
                        }
                    }, _ => true);
                }
                return addPerson;
            }
        }

        private RelayCommand editPerson;
        public RelayCommand EditPerson
        {
            get
            {
                if (editPerson == null)
                {
                    editPerson = new RelayCommand(obj =>
                    {
                        if (SelectedPersonDpo == null) return;

                        var original = SelectedPersonDpo;
                        var temp = original.ShallowCopy();

                        var roleVm = new RoleViewModel();
                        var window = new WindowNewEmployee();

                        InitializePersonDialog(temp, roleVm.ListRole, window);
                        window.DataContext = this;
                        window.Title = "Редактирование данных сотрудника";

                        if (window.ShowDialog() == true)
                        {
                            original.FirstName = temp.FirstName;
                            original.LastName = temp.LastName;
                            original.Birthday = temp.Birthday;
                            original.RoleName = temp.RoleName;

                            foreach (var person in ListPerson)
                            {
                                if (person.Id == original.Id)
                                {
                                    var roleId = 1;
                                    foreach (var role in roleVm.ListRole)
                                    {
                                        if (role.NameRole == temp.RoleName)
                                        {
                                            roleId = role.Id;
                                            break;
                                        }
                                    }
                                    person.FirstName = temp.FirstName;
                                    person.LastName = temp.LastName;
                                    person.Birthday = temp.Birthday;
                                    person.RoleId = roleId;
                                    break;
                                }
                            }
                            try
                            {
                                SaveChanges(ListPerson);
                            }
                            catch (IOException e)
                            {
                                Error = "Ошибка добавления данных в json файл\n" + e.Message;
                            }
                        }
                    }, _ => SelectedPersonDpo != null && ListPersonDpo.Count > 0);
                }
                return editPerson;
            }
        }

        private RelayCommand deletePerson;
        public RelayCommand DeletePerson
        {
            get
            {
                if (deletePerson == null)
                {
                    deletePerson = new RelayCommand(obj =>
                    {
                        var person = SelectedPersonDpo;
                        if (person == null) return;

                        var result = MessageBox.Show(
                            $"Удалить данные по сотруднику:\n{person.LastName} {person.FirstName}",
                            "Предупреждение",
                            MessageBoxButton.OKCancel,
                            MessageBoxImage.Warning);

                        if (result == MessageBoxResult.OK)
                        {
                            ListPersonDpo.Remove(person);

                            for (int i = ListPerson.Count - 1; i >= 0; i--)
                            {
                                if (ListPerson[i].Id == person.Id)
                                {
                                    ListPerson.RemoveAt(i);
                                    break;
                                }
                            }

                            SelectedPersonDpo = null;
                            try
                            {
                                SaveChanges(ListPerson);
                            }
                            catch (IOException e)
                            {
                                Error = "Ошибка добавления данных в json файл\n" + e.Message;
                            }
                        }
                    }, _ => SelectedPersonDpo != null && ListPersonDpo.Count > 0);
                }
                return deletePerson;
            }
        }

        public PersonDPO EditingPerson => _editingPerson;
        public ObservableCollection<Role> AvailableRoles => _availableRoles;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ObservableCollection<Person> LoadPerson()
        {
            _jsonPersons = File.ReadAllText(path);
            if (_jsonPersons != null)
            {
                ListPerson = JsonConvert.DeserializeObject<ObservableCollection<Person>>(_jsonPersons);
                return ListPerson;
            }
            else
            {
                return null;
            }
        }

        private void SaveChanges(ObservableCollection<Person> listPersons)
        {
            var jsonRole = JsonConvert.SerializeObject(listPersons);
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