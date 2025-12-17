using System;

namespace Estacionamiento
{
    class Program
    {
        static void Main()
        {
            Admin admin = new();
            int opcion;
            do
            {
                Console.WriteLine("1. Agregar Vehículo");
                Console.WriteLine("2. Listar Vehículos");
                Console.WriteLine("3. Mostrar Facturación Diaria");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("Seleccione el tipo de vehículo:");
                        Console.WriteLine("1. Auto");
                        Console.WriteLine("2. Camioneta");
                        Console.WriteLine("3. Moto");
                        Console.WriteLine("4. Bicicleta");
                        Console.WriteLine("5. Camión");
                        Console.Write("Opción: ");
                        if (!int.TryParse(Console.ReadLine(), out int tipo))
                        {
                            Console.WriteLine("Tipo inválido.");
                            break;
                        }

                        Console.Write("Ingrese ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int id))
                        {
                            Console.WriteLine("ID inválido.");
                            break;
                        }
                        Console.Write("Ingrese dueño: ");
                        string dueno = Console.ReadLine();
                        Vehiculo vehiculo = null;

                        switch (tipo)
                        {
                            case 1:
                                Console.Write("Cantidad de puertas: ");
                                int puertas = int.Parse(Console.ReadLine());
                                Console.Write("Tipo de combustible: ");
                                string combustible = Console.ReadLine();
                                vehiculo = new Auto(id, dueno, puertas, combustible);
                                break;
                            case 2:
                                Console.Write("Capacidad de carga (kg): ");
                                int carga = int.Parse(Console.ReadLine());
                                Console.Write("¿Es 4x4? (s/n): ");
                                bool es4x4 = Console.ReadLine().ToLower() == "s";
                                vehiculo = new Camioneta(id, dueno, carga, es4x4);
                                break;
                            case 3:
                                Console.Write("Cilindrada (cc): ");
                                int cilindrada = int.Parse(Console.ReadLine());
                                Console.Write("Tipo de moto: ");
                                string tipoMoto = Console.ReadLine();
                                vehiculo = new Moto(id, dueno, cilindrada, tipoMoto);
                                break;
                            case 4:
                                Console.Write("Tipo de bicicleta: ");
                                string tipoBici = Console.ReadLine();
                                Console.Write("Material del cuadro: ");
                                string material = Console.ReadLine();
                                vehiculo = new Bicicleta(id, dueno, tipoBici, material);
                                break;
                            case 5:
                                Console.Write("Cantidad de ejes: ");
                                int ejes = int.Parse(Console.ReadLine());
                                Console.Write("Capacidad de carga (toneladas): ");
                                int capacidad = int.Parse(Console.ReadLine());
                                vehiculo = new Camion(id, dueno, ejes, capacidad);
                                break;
                            default:
                                Console.WriteLine("Tipo inválido.");
                                break;
                        }

                        if (vehiculo != null)
                        {
                            admin.AgregarVehiculo(vehiculo);
                            Console.WriteLine("Vehículo agregado.");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Vehículos en el estacionamiento:");
                        foreach (var datos in admin.ListarVehiculos())
                        {
                            Console.WriteLine(datos);
                        }
                        break;
                    case 3:
                        int facturacion = admin.FacturacionDiaria();
                        Console.WriteLine($"Facturación diaria: ${facturacion}");
                        break;
                    case 4:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            while (opcion != 4);
        }
    }
}


