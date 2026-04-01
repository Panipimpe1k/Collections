using System;
using System.Collections.Generic;
using System.Text;

namespace Collections.Models
{
    public class CollectionItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public ItemStatus Status { get; set; }
        public string ImagePath { get; set; }
    }
}
