using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Collections.Models
{
    public class CollectionModel
    {
        public string Name { get; set; }

        public ObservableCollection<CollectionItem> Items { get; set; } = new();
    }
}
