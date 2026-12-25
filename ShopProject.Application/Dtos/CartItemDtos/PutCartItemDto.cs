using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace ShopProject.Application.Dtos.CartItemDtos
{
    public class PutCartItemDto
    {

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

    }
}
