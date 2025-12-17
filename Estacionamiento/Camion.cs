using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Camion : Vehiculo
    {
        public int NroEjes { get; set; }
        public int PesoMax { get; set; }

        public Camion(int id, string duenio, int ejes, int pesomax)
            : base(id, duenio)
        {

            NroEjes = ejes;
             PesoMax = pesomax;
        }
        public override int ObtenerCostoDiario() => Tarifas.CAMION;


        public override string ObtenerDatos()
        {
            return base.ObtenerDatos() + $" - Ejes: {NroEjes} - Peso Max.: {PesoMax}";
        }
    }
}
