using MongoDBApp.Data;
using MongoDBApp.Models;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDBApp.Services
{
    public class FacturaService
    {
        private readonly FacturaRepository _repository;
        private readonly ProductoRepository _productoRepo;

        public FacturaService()
        {
            _repository = new FacturaRepository();
            _productoRepo = new ProductoRepository();
        }

        public void CrearFactura(string cliente, List<Producto> productos)
        {
            decimal total = 0;

            foreach (var p in productos)
                total += p.Precio;

            var factura = new Factura
            {
                ClienteNombre = cliente,
                Productos = productos.ConvertAll(p => p.Nombre),
                Total = total,
                Fecha = DateTime.Now
            };

            _repository.Insert(factura);
        }

        public List<Factura> ObtenerFacturas()
        {
            return _repository.GetAll();
        }
    }
}
