using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryShared.Models.DTOs.Variant
{
    public class VariantDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public List<VariantOptionDto> VariantOptions { get; set; }
    }
}
