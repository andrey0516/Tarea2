int num_factura, cedula, localidad, cantidad_entradas, total_pagar, precio_entrada;
string nombre_cliente;
int cantidad_maxima_entradas = 4;
string continuar = "S";
int cargos_servicio;

// Estadísticas
int cantidad_entradas_norte = 0, acumulado_dinero_norte = 0;
int cantidad_entradas_sombra = 0, acumulado_dinero_sombra = 0;
int cantidad_entradas_preferencial = 0, acumulado_dinero_preferencial = 0;

while (continuar == "S" || continuar == "s")
{
    num_factura = new Random().Next(1000, 9999);

    Console.WriteLine("Ingrese la localidad que desea comprar: ");
    localidad = int.Parse(Console.ReadLine());

    Console.WriteLine("Ingrese la cantidad de entradas que desea comprar: ");
    cantidad_entradas = int.Parse(Console.ReadLine());

    Console.WriteLine("Ingrese el nombre del cliente: ");
    nombre_cliente = Console.ReadLine();

    Console.WriteLine("Ingrese el número de cédula del cliente: ");
    cedula = int.Parse(Console.ReadLine());

    Console.WriteLine("");

    precio_entrada = 0;

    if (cantidad_entradas > cantidad_maxima_entradas)
    {
        Console.WriteLine("No se pueden comprar más de 4 entradas por persona.");
        continue;
    }

    if (localidad == 1)
    {
        precio_entrada = 10500;
    }

    if (localidad == 2)
    {
        precio_entrada = 20500;
    }

    if (localidad == 3)
    {
        precio_entrada = 25500;
    }

    if (localidad != 1 && localidad != 2 && localidad != 3)
    {
        Console.WriteLine("Localidad no válida.");
        continue;
    }

    cargos_servicio = cantidad_entradas * 1000;
    total_pagar = precio_entrada * cantidad_entradas + cargos_servicio;

    // Estadísticas
    if (localidad == 1)
    {
        cantidad_entradas_norte += cantidad_entradas;
        acumulado_dinero_norte += total_pagar;
    }

    if (localidad == 2)
    {
        cantidad_entradas_sombra += cantidad_entradas;
        acumulado_dinero_sombra += total_pagar;
    }

    if (localidad == 3)
    {
        cantidad_entradas_preferencial += cantidad_entradas;
        acumulado_dinero_preferencial += total_pagar;
    }

    Console.WriteLine("Número de factura: " + num_factura);
    Console.WriteLine("Nombre del cliente: " + nombre_cliente);
    Console.WriteLine("Número de cédula: " + cedula);
    Console.WriteLine("Localidad: " + localidad);
    Console.WriteLine("Cantidad de entradas: " + cantidad_entradas);
    Console.WriteLine("Precio por entrada: " + precio_entrada);
    Console.WriteLine("Cargos de servicio: " + cargos_servicio);
    Console.WriteLine("Total a pagar: " + total_pagar);
    Console.WriteLine("");

    Console.WriteLine("¿Desea realizar otra compra? (S/N)");
    continuar = Console.ReadLine();
    Console.WriteLine("");
}

// Estadísticas finales
Console.WriteLine("===== ESTADISTICAS =====");

Console.WriteLine("Cantidad Entradas Localidad Sol Norte/Sur: " + cantidad_entradas_norte);
Console.WriteLine("Acumulado Dinero Localidad Sol Norte/Sur: " + acumulado_dinero_norte);

Console.WriteLine("Cantidad Entradas Localidad Sombra Este/Oeste: " + cantidad_entradas_sombra);
Console.WriteLine("Acumulado Dinero Localidad Sombra Este/Oeste: " + acumulado_dinero_sombra);

Console.WriteLine("Cantidad Entradas Localidad Preferencial: " + cantidad_entradas_preferencial);
Console.WriteLine("Acumulado Dinero Localidad Preferencial: " + acumulado_dinero_preferencial);