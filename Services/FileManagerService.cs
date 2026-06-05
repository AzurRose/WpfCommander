using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WpfCommander.Models;

namespace WpfCommander.Services
{
    public class FileManagerService
    {
        // Получить список логических дисков
        public List<string> GetDrives()
        {
            return DriveInfo.GetDrives()
                .Where(d => d.IsReady)
                .Select(d => d.Name)
                .ToList();
        }

        // Получить содержимое директории
        public List<FileSystemItem> GetDirectoryContents(string path)
        {
            var items = new List<FileSystemItem>();

            // Добавляем элемент ".." для перехода на уровень выше
            var dirInfo = new DirectoryInfo(path);
            if (dirInfo.Parent != null)
            {
                items.Add(new FileSystemItem
                {
                    Name = "..",
                    Type = "Папка",
                    Size = "",
                    DateModified = dirInfo.LastWriteTime,
                    IsDirectory = true,
                    FullPath = dirInfo.Parent.FullName
                });
            }

            // Папки
            try
            {
                foreach (var dir in dirInfo.GetDirectories())
                {
                    try
                    {
                        items.Add(new FileSystemItem
                        {
                            Name = dir.Name,
                            Type = "Папка",
                            Size = "<Папка>",
                            DateModified = dir.LastWriteTime,
                            IsDirectory = true,
                            FullPath = dir.FullName
                        });
                    }
                    catch (UnauthorizedAccessException) { /* пропускаем недоступные */ }
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Отказано в доступе");
            }

            // Файлы
            try
            {
                foreach (var file in dirInfo.GetFiles())
                {
                    try
                    {
                        items.Add(new FileSystemItem
                        {
                            Name = file.Name,
                            Type = string.IsNullOrEmpty(file.Extension) ? "Файл" : file.Extension.TrimStart('.').ToUpper(),
                            Size = FormatSize(file.Length),
                            DateModified = file.LastWriteTime,
                            IsDirectory = false,
                            FullPath = file.FullName
                        });
                    }
                    catch (UnauthorizedAccessException) { /* пропускаем недоступные */ }
                }
            }
            catch (UnauthorizedAccessException)
            {
                throw new UnauthorizedAccessException("Отказано в доступе");
            }

            return items;
        }

        // Копирование файлов/папок
        public void Copy(IEnumerable<FileSystemItem> items, string destinationDir)
        {
            foreach (var item in items)
            {
                if (item.Name == "..") continue;

                string destPath = Path.Combine(destinationDir, item.Name);

                if (item.IsDirectory)
                {
                    CopyDirectory(item.FullPath, destPath);
                }
                else
                {
                    if (!File.Exists(item.FullPath))
                        throw new FileNotFoundException($"Файл не найден: {item.FullPath}");

                    File.Copy(item.FullPath, destPath, overwrite: true);
                }
            }
        }

        // Перемещение файлов/папок
        public void Move(IEnumerable<FileSystemItem> items, string destinationDir)
        {
            foreach (var item in items)
            {
                if (item.Name == "..") continue;

                string destPath = Path.Combine(destinationDir, item.Name);

                if (item.IsDirectory)
                {
                    if (Directory.Exists(destPath))
                        Directory.Delete(destPath, recursive: true);
                    Directory.Move(item.FullPath, destPath);
                }
                else
                {
                    if (!File.Exists(item.FullPath))
                        throw new FileNotFoundException($"Файл не найден: {item.FullPath}");

                    if (File.Exists(destPath))
                        File.Delete(destPath);

                    File.Move(item.FullPath, destPath);
                }
            }
        }

        // Создание папки
        public void CreateDirectory(string parentPath, string folderName)
        {
            string newPath = Path.Combine(parentPath, folderName);
            if (Directory.Exists(newPath))
                throw new IOException($"Папка '{folderName}' уже существует.");
            Directory.CreateDirectory(newPath);
        }

        // Удаление файлов/папок
        public void Delete(IEnumerable<FileSystemItem> items)
        {
            foreach (var item in items)
            {
                if (item.Name == "..") continue;

                if (item.IsDirectory)
                {
                    if (Directory.Exists(item.FullPath))
                        Directory.Delete(item.FullPath, recursive: true);
                }
                else
                {
                    if (File.Exists(item.FullPath))
                        File.Delete(item.FullPath);
                }
            }
        }

        // Рекурсивное копирование директории
        private void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, overwrite: true);
            }

            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectory(subDir, destSubDir);
            }
        }

        // Форматирование размера файла
        private string FormatSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} Б";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} КБ";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024):F1} МБ";
            return $"{bytes / (1024.0 * 1024 * 1024):F1} ГБ";
        }
    }
}
