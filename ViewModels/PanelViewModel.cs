using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using WpfCommander.Models;
using WpfCommander.Services;

namespace WpfCommander.ViewModels
{
    public class PanelViewModel : INotifyPropertyChanged
    {
        private readonly FileManagerService _service;

        private string _currentPath;
        private string _selectedDrive;
        private ObservableCollection<FileSystemItem> _items;
        private List<FileSystemItem> _selectedItems;
        private List<string> _drives;

        public string CurrentPath
        {
            get => _currentPath;
            set { _currentPath = value; OnPropertyChanged(); }
        }

        public string SelectedDrive
        {
            get => _selectedDrive;
            set
            {
                _selectedDrive = value;
                OnPropertyChanged();
                if (value != null)
                    Navigate(value);
            }
        }

        public ObservableCollection<FileSystemItem> Items
        {
            get => _items;
            set { _items = value; OnPropertyChanged(); }
        }

        public List<FileSystemItem> SelectedItems
        {
            get => _selectedItems ?? new List<FileSystemItem>();
            set { _selectedItems = value; OnPropertyChanged(); }
        }

        public List<string> Drives
        {
            get => _drives;
            set { _drives = value; OnPropertyChanged(); }
        }

        public PanelViewModel(FileManagerService service)
        {
            _service = service;
            Items = new ObservableCollection<FileSystemItem>();
            SelectedItems = new List<FileSystemItem>();
            Drives = _service.GetDrives();

            // Открываем первый диск по умолчанию
            if (Drives.Count > 0)
            {
                _selectedDrive = Drives[0];
                Navigate(Drives[0]);
            }
        }

        // Навигация в директорию
        public string Navigate(string path)
        {
            try
            {
                var contents = _service.GetDirectoryContents(path);
                Items.Clear();
                foreach (var item in contents)
                    Items.Add(item);

                CurrentPath = path;

                // Синхронизируем ComboBox с текущим диском
                var drive = Drives.FirstOrDefault(d => path.StartsWith(d, StringComparison.OrdinalIgnoreCase));
                if (drive != null && _selectedDrive != drive)
                {
                    _selectedDrive = drive;
                    OnPropertyChanged(nameof(SelectedDrive));
                }

                return null; // нет ошибки
            }
            catch (UnauthorizedAccessException ex)
            {
                return ex.Message;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Обновить содержимое текущей директории
        public void Refresh()
        {
            if (!string.IsNullOrEmpty(CurrentPath))
                Navigate(CurrentPath);
        }

        // Получить список выбранных элементов (без "..")
        public List<FileSystemItem> GetSelectedItemsWithoutParent()
        {
            return SelectedItems.Where(i => i.Name != "..").ToList();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
