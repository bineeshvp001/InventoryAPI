using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryShared.Models.DTOs.Stock
{
    public class StockViewDto
    {
        public int SubVariantId { get; set; }
        public string SubVariantName { get; set; }
        public int Quantity { get; set; }
    }
}
