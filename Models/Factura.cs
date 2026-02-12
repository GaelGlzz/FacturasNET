using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace MongoDBApp.Models
{
    public class Factura
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string ClienteNombre { get; set; }
        public List<string> Productos { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
    }
}
