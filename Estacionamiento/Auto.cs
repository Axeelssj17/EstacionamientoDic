using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Auto : Vehiculo
    {
        public int CantPuertas { get; set; }
        public string Combustible { get; set; }

        public Auto(int id, string duenio, int cantpuertas, string combustible)
            : base(id, duenio)
        {
            CantPuertas = cantpuertas;
            Combustible = combustible;
        }

        public override int ObtenerCostoDiario() => Tarifas.AUTO;

        public override string ObtenerDatos()
        {
            return base.ObtenerDatos() + $" - Cantidad de puertas: {CantPuertas} - Combustible: {Combustible}";
        }
    }
}

