using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Moto : Vehiculo
    {
        public int Cilindrada { get; set; }
        public string Tipo { get; set; }

        public Moto(int id, string duenio, int cilindrada, string tipo)
            : base(id, duenio)
        {

             Cilindrada = cilindrada;
             Tipo = tipo;

        }
        public override int ObtenerCostoDiario() => Tarifas.MOTO;


        public override string ObtenerDatos()
        {
            return base.ObtenerDatos() + $" - Cilindrada: {Cilindrada} - Tipo: {Tipo}";
        }
    }
}
