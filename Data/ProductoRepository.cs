using MongoDB.Bson;
using MongoDB.Driver;
using MongoDBApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MongoDBApp.Data
{
    public class ProductoRepository
    {
        private readonly IMongoCollection<Producto> _collection;

        public ProductoRepository()
        {
            _collection = MongoConnection.Instance.Database
                .GetCollection<Producto>("productos");
        }

        public List<Producto> GetAll() => _collection.Find(_ => true).ToList();

        public void Insert(Producto producto) => _collection.InsertOne(producto);

        public void Delete(ObjectId id)
        {
            var filter = Builders<Producto>.Filter.Eq(p => p.Id, id);
            _collection.DeleteOne(filter);
        }

        public void Update(Producto producto)
        {
            var filter = Builders<Producto>.Filter.Eq(p => p.Id, producto.Id);
            _collection.ReplaceOne(filter, producto);
        }
    }
}
