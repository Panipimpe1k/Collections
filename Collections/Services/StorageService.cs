using Collections.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Collections.Services
{
    public class StorageService
    {
        private readonly string _dataFolder;

        public StorageService()
        {
            _dataFolder = Path.Combine(FileSystem.AppDataDirectory, "collections_data");
            Directory.CreateDirectory(_dataFolder);
            System.Diagnostics.Debug.WriteLine($"[Collections] Ścieżka danych: {_dataFolder}");
        }

        // Zwraca listę wszystkich kolekcji (bez elementów)
        public List<Collection> LoadAllCollections()
        {
            var collections = new List<Collection>();
            var indexFile = Path.Combine(_dataFolder, "index.txt");

            if (!File.Exists(indexFile))
                return collections;

            var lines = File.ReadAllLines(indexFile);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length < 2) continue;

                collections.Add(new Collection
                {
                    Id = parts[0],
                    Name = parts[1]
                });
            }

            return collections;
        }

        // Wczytuje elementy konkretnej kolekcji
        public List<Item> LoadItems(string collectionId)
        {
            var items = new List<Item>();
            var file = Path.Combine(_dataFolder, $"{collectionId}.txt");

            if (!File.Exists(file))
                return items;

            var lines = File.ReadAllLines(file);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var item = Item.Deserialize(line);
                if (item != null)
                    items.Add(item);
            }

            return items;
        }

        // Zapisuje indeks wszystkich kolekcji
        public void SaveCollectionIndex(List<Collection> collections)
        {
            var indexFile = Path.Combine(_dataFolder, "index.txt");
            var lines = collections.Select(c => $"{c.Id}|{c.Name}");
            File.WriteAllLines(indexFile, lines);
        }

        // Zapisuje elementy jednej kolekcji
        public void SaveItems(string collectionId, List<Item> items)
        {
            var file = Path.Combine(_dataFolder, $"{collectionId}.txt");
            var lines = items.Select(i => i.Serialize());
            File.WriteAllLines(file, lines);
        }

        // Usuwa plik kolekcji
        public void DeleteCollection(string collectionId)
        {
            var file = Path.Combine(_dataFolder, $"{collectionId}.txt");
            if (File.Exists(file))
                File.Delete(file);
        }

        // Kopiuje obraz do folderu danych aplikacji i zwraca nową ścieżkę
        public async Task<string> SaveImageAsync(string sourcePath, string itemId)
        {
            if (string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
                return string.Empty;

            var ext = Path.GetExtension(sourcePath);
            var destPath = Path.Combine(_dataFolder, $"img_{itemId}{ext}");
            File.Copy(sourcePath, destPath, overwrite: true);
            return destPath;
        }
    }
}