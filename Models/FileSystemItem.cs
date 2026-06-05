using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace WpfCommander.Models
{
    public class FileSystemItem : INotifyPropertyChanged
    {
        private string _name;
        private string _type;
        private string _size;
        private DateTime _dateModified;
        private bool _isDirectory;
        private string _fullPath;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        public string Size
        {
            get => _size;
            set { _size = value; OnPropertyChanged(); }
        }

        public DateTime DateModified
        {
            get => _dateModified;
            set { _dateModified = value; OnPropertyChanged(); }
        }

        public bool IsDirectory
        {
            get => _isDirectory;
            set { _isDirectory = value; OnPropertyChanged(); }
        }

        public string FullPath
        {
            get => _fullPath;
            set { _fullPath = value; OnPropertyChanged(); }
        }

        public string DateModifiedFormatted => DateModified.ToString("dd.MM.yyyy HH:mm");

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
