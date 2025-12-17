using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Camioneta : Vehiculo
    {
        public int CapCarga { get; set; }
        public bool CuatroXCuatro { get; set; }

        public Camioneta(int id, string duenio, int capcarga, bool cuatroXcuatro)
            : base(id, duenio)
        {

             CapCarga = capcarga;
             CuatroXCuatro = cuatroXcuatro;

        }
        public override int ObtenerCostoDiario() => Tarifas.CAMIONETA;


        public override string ObtenerDatos()
        {
            return base.ObtenerDatos() + $" - Capacidad de carga: {CapCarga} - 4x4 (SI / NO): {CuatroXCuatro}";
        }
    }
}
