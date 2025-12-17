using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Bicicleta : Vehiculo
    {
        public string Tipo { get; set; }
        public string Material { get; set; }

        public Bicicleta(int id, string duenio, string tipo, string material)
            : base(id, duenio)
        {

             Tipo = tipo;
             Material = material;
        }
        public override int ObtenerCostoDiario() => Tarifas.BICICLETA;


        public override string ObtenerDatos()
        {
            return base.ObtenerDatos() + $" - Tipo: {Tipo} - Peso Max.: {Material}";
        }
    }
}
