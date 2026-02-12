using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MongoDBApp.Models
{
    public class Producto
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
}
