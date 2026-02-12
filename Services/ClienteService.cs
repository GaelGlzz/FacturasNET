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
    public class ClienteService
    {
        private readonly ClienteRepository _repository;

        public ClienteService()
        {
            _repository = new ClienteRepository();
        }

        public List<Cliente> GetClientes()
        {
            return _repository.GetAll();
        }

        public void CrearCliente(string nombre, string rfc)
        {
            var cliente = new Cliente
            {
                Nombre = nombre,
                RFC = rfc
            };

            _repository.Insert(cliente);
        }

        public void ActualizarCliente(ObjectId id, string nombre, string rfc)
        {
            var cliente = new Cliente
            {
                Id = id,
                Nombre = nombre,
                RFC = rfc
            };

            _repository.Update(cliente);
        }

        public void EliminarCliente(ObjectId id)
        {
            _repository.Delete(id);
        }
    }
}
