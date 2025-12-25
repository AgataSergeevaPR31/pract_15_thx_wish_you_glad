using System;
using System.Collections.Generic;

namespace pract_15.Models
{
    public partial class ProductTag
    {
        public int ProductId { get; set; }
        public int TagId { get; set; }

        public virtual Product Product { get; set; } = null!;
        public virtual Tag Tag { get; set; } = null!;
    }
}