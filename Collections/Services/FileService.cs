using Collections.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Collections.Services
{
    public static class FileService
    {
        private static string filePath = Path.Combine(FileSystem.AppDataDirectory, "collections.txt");

        public static string GetFilePath()
        {
            return filePath;
        }

        public static void Save(List<CollectionModel> collections)
        {
            StringBuilder sb = new();

            foreach (var collection in collections)
            {
                sb.AppendLine($"#Collection|{collection.Name})");

                foreach (var item in collection.Items)
                {
                    sb.AppendLine($"ITEM|{item.Name}|{item.Quantity}|{item.Price}|{item.Status}|{item.ImagePath}");

                }
                sb.AppendLine("#END");
            }

            File.WriteAllText(filePath, sb.ToString());
        }
        public static List<CollectionModel> Load()
        {
            var collections = new List<CollectionModel>();

            if (!File.Exists(filePath))
                return collections;

            var lines = File.ReadAllLines(filePath);

            CollectionModel currentCollection = null;

            foreach (var line in lines)
            {
                if (line.StartsWith("#COLLECTION"))
                {
                    var name = line.Split('|')[1];
                    currentCollection = new CollectionModel { Name = name };
                    collections.Add(currentCollection);
                }
                else if (line.StartsWith("ITEM"))
                {
                    var parts = line.Split('|');

                    var item = new CollectionItem
                    {
                        Name = parts[1],
                        Quantity = int.Parse(parts[2]),
                        Price = decimal.Parse(parts[3]),
                        Status = Enum.Parse<ItemStatus>(parts[4]),
                        ImagePath = parts[5]
                    };

                    currentCollection?.Items.Add(item);
                }
            }
            return collections;
        }
    }
}
