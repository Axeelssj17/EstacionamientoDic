using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estacionamiento
{
    public class Admin
    {
        private List<Vehiculo> vehiculos = new();

        public void AgregarVehiculo(Vehiculo v)
        {
            vehiculos.Add(v);
        }

        public IEnumerable<string> ListarVehiculos()
        {
            return vehiculos.Select(v => v.ObtenerDatos());
        }

        public int FacturacionDiaria()
        {
            return vehiculos.Sum(v => v.ObtenerCostoDiario());
        }
    }
}
