using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryShared.Models.DTOs.Variant
{
    public class VariantOptionDto
    {
        public int Id { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
