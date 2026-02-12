using MongoDB.Bson;
using MongoDBApp.Data;
using MongoDBApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDBApp.Services
{
    public class ProductoService
    {
        private readonly ProductoRepository _repository;

        public ProductoService()
        {
            _repository = new ProductoRepository();
        }

        public List<Producto> GetProductos()
        {
            return _repository.GetAll();
        }

        public void CrearProducto(string nombre, decimal precio)
        {
            var producto = new Producto
            {
                Nombre = nombre,
                Precio = precio
            };

            _repository.Insert(producto);
        }

        public void EliminarProducto(ObjectId id)
        {
            _repository.Delete(id);
        }

        public void ActualizarProducto(ObjectId id, string nombre, decimal precio)
        {
            var producto = new Producto
            {
                Id = id,
                Nombre = nombre,
                Precio = precio
            };

            _repository.Update(producto);
        }
    }
}
