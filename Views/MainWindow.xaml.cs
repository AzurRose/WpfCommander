using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfCommander.Models;
using WpfCommander.Services;
using WpfCommander.ViewModels;

namespace WpfCommander.Views
{
    public partial class MainWindow : Window
    {
        // ViewModel для всего окна
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();

            var service = new FileManagerService();
            _vm = new MainViewModel(service);
            DataContext = _vm;
        }

        // ======== Навигация — Левая панель ========
        private void LeftListView_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = LeftListView.SelectedItem as FileSystemItem;
            if (item == null) return;

            if (item.IsDirectory)
            {
                string error = _vm.LeftPanel.Navigate(item.FullPath);
                if (error != null) ShowError(error);
            }
        }

        private void LeftListView_GotFocus(object sender, RoutedEventArgs e)
        {
            _vm.ActivePanel = _vm.LeftPanel;
            _vm.PassivePanel = _vm.RightPanel;
        }

        private void LeftListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _vm.LeftPanel.SelectedItems = LeftListView.SelectedItems.Cast<FileSystemItem>().ToList();
        }

        // ======== Навигация — Правая панель ========
        private void RightListView_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            var item = RightListView.SelectedItem as FileSystemItem;
            if (item == null) return;

            if (item.IsDirectory)
            {
                string error = _vm.RightPanel.Navigate(item.FullPath);
                if (error != null) ShowError(error);
            }
        }

        private void RightListView_GotFocus(object sender, RoutedEventArgs e)
        {
            _vm.ActivePanel = _vm.RightPanel;
            _vm.PassivePanel = _vm.LeftPanel;
        }

        private void RightListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _vm.RightPanel.SelectedItems = RightListView.SelectedItems.Cast<FileSystemItem>().ToList();
        }

        // ======== Горячие клавиши ========
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.F5: BtnCopy_Click(sender, e); break;
                case Key.F6: BtnMove_Click(sender, e); break;
                case Key.F7: BtnNewFolder_Click(sender, e); break;
                case Key.F8: BtnDelete_Click(sender, e); break;
            }
        }

        // ======== Кнопки ========
        private void BtnCopy_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = _vm.ActivePanel.GetSelectedItemsWithoutParent();
            if (selectedItems.Count == 0)
            {
                ShowInfo("Выберите файлы или папки для копирования.");
                return;
            }

            string dest = _vm.PassivePanel.CurrentPath;
            string names = string.Join(", ", selectedItems.Select(i => i.Name));
            var result = MessageBox.Show(
                $"Копировать следующие элементы:\n{names}\n\nВ директорию:\n{dest}?",
                "Подтверждение копирования",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _vm.Service.Copy(selectedItems, dest);
                _vm.PassivePanel.Refresh();
                _vm.ActivePanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Отказано в доступе");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при копировании: {ex.Message}");
            }
        }

        private void BtnMove_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = _vm.ActivePanel.GetSelectedItemsWithoutParent();
            if (selectedItems.Count == 0)
            {
                ShowInfo("Выберите файлы или папки для перемещения.");
                return;
            }

            string dest = _vm.PassivePanel.CurrentPath;
            string names = string.Join(", ", selectedItems.Select(i => i.Name));
            var result = MessageBox.Show(
                $"Переместить следующие элементы:\n{names}\n\nВ директорию:\n{dest}?",
                "Подтверждение перемещения",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _vm.Service.Move(selectedItems, dest);
                _vm.PassivePanel.Refresh();
                _vm.ActivePanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Отказано в доступе");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при перемещении: {ex.Message}");
            }
        }

        private void BtnNewFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new NewFolderDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                string folderName = dialog.FolderName;
                if (string.IsNullOrWhiteSpace(folderName))
                {
                    ShowError("Имя папки не может быть пустым.");
                    return;
                }

                try
                {
                    _vm.Service.CreateDirectory(_vm.ActivePanel.CurrentPath, folderName);
                    _vm.ActivePanel.Refresh();
                }
                catch (UnauthorizedAccessException)
                {
                    ShowError("Отказано в доступе");
                }
                catch (Exception ex)
                {
                    ShowError($"Ошибка при создании папки: {ex.Message}");
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItems = _vm.ActivePanel.GetSelectedItemsWithoutParent();
            if (selectedItems.Count == 0)
            {
                ShowInfo("Выберите файлы или папки для удаления.");
                return;
            }

            string names = string.Join(", ", selectedItems.Select(i => i.Name));
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить следующие элементы?\n{names}",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                _vm.Service.Delete(selectedItems);
                _vm.ActivePanel.Refresh();
            }
            catch (UnauthorizedAccessException)
            {
                ShowError("Отказано в доступе");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при удалении: {ex.Message}");
            }
        }

        // ======== Вспомогательные методы ========
        private void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
