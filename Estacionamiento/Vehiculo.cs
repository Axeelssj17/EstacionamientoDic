using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public abstract class Vehiculo
    {
        public int Id { get; set; }
        public string Duenio { get; set; }
        protected Vehiculo(int id, string dueno)
        {
            Id = id;
            Duenio = dueno;
        }

        public abstract int ObtenerCostoDiario();

        public virtual string ObtenerDatos()
        {
            return $"ID: {Id}, Dueño: {Duenio}";
        }
    }
}
