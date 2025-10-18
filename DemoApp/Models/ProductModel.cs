using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DemoApp.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public int Precio { get; set; }
        public string Descripcion { get; set; }

        public string Marca { get; set; }

    }
}