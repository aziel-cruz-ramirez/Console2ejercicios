using System;

class Program
{
    static void Main(string[] args)
    {
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    EjecutarRegistroEstudiante();
                    break;
                case "2":
                    EjecutarConversionTipos();
                    break;
                case "3":
                    EjecutarCalculoSalario();
                    break;
                case "4":
                    EjecutarInventarioProducto();
                    break;
                case "5":
                    EjecutarInformacionClimatica();
                    break;
                case "6":
                    EjecutarDatosPelicula();
                    break;
                case "7":
                    EjecutarCalculadoraIMC();
                    break;
                case "8":
                    EjecutarSimuladorBancario();
                    break;
                case "9":
                    EjecutarAgendaTelefonica();
                    break;
                case "10":
                    EjecutarFacturaBasica();
                    break;
                case "0":
                    continuar = false;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Por favor, selecciona una opción del menú.");
                    break;
            }

            if (continuar)
            {
                Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
                Console.ReadKey();
            }
        }

        Console.WriteLine("Saliendo de la aplicación. ¡Hasta luego!");
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("======================================");
        Console.WriteLine("  Menú de Ejercicios de Programación  ");
        Console.WriteLine("======================================");
        Console.WriteLine("1.  Registro de estudiante");
        Console.WriteLine("2.  Conversión de tipos");
        Console.WriteLine("3.  Cálculo de salario");
        Console.WriteLine("4.  Inventario de producto");
        Console.WriteLine("5.  Información climática");
        Console.WriteLine("6.  Datos de una película");
        Console.WriteLine("7.  Calculadora de IMC");
        Console.WriteLine("8.  Simulador bancario");
        Console.WriteLine("9.  Agenda telefónica simple");
        Console.WriteLine("10. Factura básica");
        Console.WriteLine("--------------------------------------");
        Console.WriteLine("0. Salir");
        Console.WriteLine("======================================");
        Console.Write("Selecciona una opción: ");
    }

    private static void MostrarMensajeError()
    {
        Console.WriteLine("Entrada no válida. Por favor, ingresa un número válido.");
        Console.WriteLine("Presiona cualquier tecla para reintentar...");
        Console.ReadKey();
        Console.Clear();
    }

    // --- Lógica de los Ejercicios ---

    static void EjecutarRegistroEstudiante()
    {
        Console.Clear();
        Console.WriteLine("--- 1. Registro de estudiante ---");

        Console.Write("Ingresa el nombre del estudiante: ");
        string nombre = Console.ReadLine();

        int edad = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa la edad (entero): ");
            entradaValida = int.TryParse(Console.ReadLine(), out edad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float altura = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la altura en metros (ej: 1.75): ");
            entradaValida = float.TryParse(Console.ReadLine(), out altura);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        char genero = ' ';
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el género (M/F): ");
            string generoStr = Console.ReadLine();
            entradaValida = char.TryParse(generoStr, out genero);
            if (!entradaValida || (genero != 'M' && genero != 'F' && genero != 'm' && genero != 'f'))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa 'M' o 'F'.");
                Console.WriteLine("Presiona cualquier tecla para reintentar...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("--- 1. Registro de estudiante ---");
                Console.WriteLine($"Nombre: {nombre}");
                Console.WriteLine($"Edad: {edad}");
                Console.WriteLine($"Altura: {altura:F2}");
                entradaValida = false;
            }
        } while (!entradaValida);

        bool inscrito = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Está inscrito? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out inscrito);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        Console.WriteLine("\n--- Información del Estudiante ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Altura: {altura:F2} m");
        Console.WriteLine($"Género: {genero}");
        Console.WriteLine($"Inscrito: {inscrito}");
    }

    static void EjecutarConversionTipos()
    {
        Console.Clear();
        Console.WriteLine("--- 2. Conversión de tipos ---");

        Console.Write("Ingresa tu nombre: ");
        string nombre = Console.ReadLine();

        int añoNacimiento = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa tu año de nacimiento (ej: 1990): ");
            entradaValida = int.TryParse(Console.ReadLine(), out añoNacimiento);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int estaturaCm = 0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu estatura en centímetros (ej: 175): ");
            entradaValida = int.TryParse(Console.ReadLine(), out estaturaCm);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double pesoKg = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu peso en kilogramos (ej: 70.5): ");
            entradaValida = double.TryParse(Console.ReadLine(), out pesoKg);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool haceEjercicio = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Haces ejercicio regularmente? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out haceEjercicio);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float estaturaM = (float)estaturaCm / 100.0f;
        int edadActual = DateTime.Now.Year - añoNacimiento;

        Console.WriteLine("\n--- Información del Usuario ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edadActual} años");
        Console.WriteLine($"Estatura: {estaturaM:F2} m");
        Console.WriteLine($"Peso: {pesoKg} kg");
        Console.WriteLine($"Hace ejercicio: {haceEjercicio}");
    }

    static void EjecutarCalculoSalario()
    {
        Console.Clear();
        Console.WriteLine("--- 3. Cálculo de salario ---");

        Console.Write("Ingresa el nombre del empleado: ");
        string nombre = Console.ReadLine();

        int edad = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa la edad: ");
            entradaValida = int.TryParse(Console.ReadLine(), out edad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double salarioBase = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el salario base mensual: ");
            entradaValida = double.TryParse(Console.ReadLine(), out salarioBase);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool recibeBono = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Recibe bono? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out recibeBono);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        char categoria = ' ';
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la categoría laboral (A/B/C): ");
            string categoriaStr = Console.ReadLine();
            entradaValida = char.TryParse(categoriaStr, out categoria);
            if (!entradaValida || (categoria != 'A' && categoria != 'B' && categoria != 'C'))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa 'A', 'B' o 'C'.");
                Console.WriteLine("Presiona cualquier tecla para reintentar...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("--- 3. Cálculo de salario ---");
                Console.WriteLine($"Nombre: {nombre}");
                Console.WriteLine($"Edad: {edad}");
                Console.WriteLine($"Salario Base: {salarioBase:C}");
                Console.WriteLine($"Recibe Bono: {recibeBono}");
                entradaValida = false;
            }
        } while (!entradaValida);

        double bonoFijo = recibeBono ? 200.0 : 0.0;
        double salarioTotal = salarioBase + bonoFijo;

        Console.WriteLine("\n--- Resumen de Empleado ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Salario Base: {salarioBase:C}");
        Console.WriteLine($"Categoría: {categoria}");
        Console.WriteLine($"Bono aplicado: {recibeBono}");
        Console.WriteLine($"Salario Total: {salarioTotal:C}");
    }

    static void EjecutarInventarioProducto()
    {
        Console.Clear();
        Console.WriteLine("--- 4. Inventario de producto ---");

        Console.Write("Ingresa el nombre del producto: ");
        string nombre = Console.ReadLine();

        int codigo = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa el código del producto: ");
            entradaValida = int.TryParse(Console.ReadLine(), out codigo);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float precio = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el precio unitario: ");
            entradaValida = float.TryParse(Console.ReadLine(), out precio);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int cantidad = 0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la cantidad en inventario: ");
            entradaValida = int.TryParse(Console.ReadLine(), out cantidad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool activo = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Está activo para la venta? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out activo);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float valorTotal = precio * cantidad;

        Console.WriteLine("\n--- Resumen del Producto ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Código: {codigo}");
        Console.WriteLine($"Precio: {precio:C}");
        Console.WriteLine($"Cantidad en inventario: {cantidad}");
        Console.WriteLine($"Activo para la venta: {activo}");
        Console.WriteLine($"Valor total en inventario: {valorTotal:C}");
    }

    static void EjecutarInformacionClimatica()
    {
        Console.Clear();
        Console.WriteLine("--- 5. Información climática ---");

        Console.Write("Ingresa el nombre de la ciudad: ");
        string ciudad = Console.ReadLine();

        double temperatura = 0.0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa la temperatura actual en °C: ");
            entradaValida = double.TryParse(Console.ReadLine(), out temperatura);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int humedad = 0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la humedad en % (0-100): ");
            entradaValida = int.TryParse(Console.ReadLine(), out humedad);
            if (!entradaValida || humedad < 0 || humedad > 100)
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa un número entre 0 y 100.");
                Console.WriteLine("Presiona cualquier tecla para reintentar...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("--- 5. Información climática ---");
                Console.WriteLine($"Ciudad: {ciudad}");
                Console.WriteLine($"Temperatura: {temperatura:F1}°C");
                entradaValida = false;
            }
        } while (!entradaValida);

        float probabilidadLluvia = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la probabilidad de lluvia en % (ej: 0.5 para 50%): ");
            entradaValida = float.TryParse(Console.ReadLine(), out probabilidadLluvia);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool lloviendo = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Está lloviendo actualmente? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out lloviendo);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        Console.WriteLine("\n--- Reporte del Clima ---");
        Console.WriteLine($"Ciudad: {ciudad}");
        Console.WriteLine($"Temperatura: {temperatura:F1}°C");
        Console.WriteLine($"Humedad: {humedad}%");
        Console.WriteLine($"Probabilidad de lluvia: {probabilidadLluvia * 100:F0}%");
        Console.WriteLine($"Lloviendo actualmente: {lloviendo}");
    }

    static void EjecutarDatosPelicula()
    {
        Console.Clear();
        Console.WriteLine("--- 6. Datos de una película ---");

        Console.Write("Ingresa el título de la película: ");
        string titulo = Console.ReadLine();

        int añoEstreno = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa el año de estreno: ");
            entradaValida = int.TryParse(Console.ReadLine(), out añoEstreno);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float duracionMinutos = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la duración en minutos: ");
            entradaValida = float.TryParse(Console.ReadLine(), out duracionMinutos);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double calificacion = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu calificación (1.0 - 10.0): ");
            entradaValida = double.TryParse(Console.ReadLine(), out calificacion);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool disponibleStreaming = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Está disponible en streaming? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out disponibleStreaming);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int horas = (int)duracionMinutos / 60;
        int minutosRestantes = (int)duracionMinutos % 60;

        Console.WriteLine("\n--- Información de la Película ---");
        Console.WriteLine($"Título: {titulo}");
        Console.WriteLine($"Año de Estreno: {añoEstreno}");
        Console.WriteLine($"Duración: {horas}h {minutosRestantes}min");
        Console.WriteLine($"Calificación: {calificacion:F1}/10.0");
        Console.WriteLine($"Disponible en Streaming: {disponibleStreaming}");
    }

    static void EjecutarCalculadoraIMC()
    {
        Console.Clear();
        Console.WriteLine("--- 7. Calculadora de IMC ---");

        Console.Write("Ingresa tu nombre: ");
        string nombre = Console.ReadLine();

        int edad = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa tu edad: ");
            entradaValida = int.TryParse(Console.ReadLine(), out edad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float pesoKg = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu peso en kg: ");
            entradaValida = float.TryParse(Console.ReadLine(), out pesoKg);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double estaturaM = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu estatura en metros (ej: 1.75): ");
            entradaValida = double.TryParse(Console.ReadLine(), out estaturaM);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        char genero = ' ';
        entradaValida = false;
        do
        {
            Console.Write("Ingresa tu género (M/F): ");
            string generoStr = Console.ReadLine();
            entradaValida = char.TryParse(generoStr, out genero);
            if (!entradaValida || (genero != 'M' && genero != 'F' && genero != 'm' && genero != 'f'))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa 'M' o 'F'.");
                Console.WriteLine("Presiona cualquier tecla para reintentar...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("--- 7. Calculadora de IMC ---");
                Console.WriteLine($"Nombre: {nombre}");
                Console.WriteLine($"Edad: {edad}");
                Console.WriteLine($"Peso: {pesoKg:F1}");
                Console.WriteLine($"Estatura: {estaturaM:F2}");
                entradaValida = false;
            }
        } while (!entradaValida);

        double imc = pesoKg / (estaturaM * estaturaM);

        string clasificacionIMC;
        if (imc < 18.5)
            clasificacionIMC = "Bajo peso";
        else if (imc >= 18.5 && imc < 25)
            clasificacionIMC = "Normal";
        else if (imc >= 25 && imc < 30)
            clasificacionIMC = "Sobrepeso";
        else
            clasificacionIMC = "Obesidad";

        Console.WriteLine("\n--- Resumen Personal ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Género: {genero}");
        Console.WriteLine($"Peso: {pesoKg:F1} kg");
        Console.WriteLine($"Estatura: {estaturaM:F2} m");
        Console.WriteLine($"IMC: {imc:F2} ({clasificacionIMC})");
    }

    static void EjecutarSimuladorBancario()
    {
        Console.Clear();
        Console.WriteLine("--- 8. Simulador bancario ---");

        Console.Write("Ingresa el nombre del cliente: ");
        string nombreCliente = Console.ReadLine();

        int numeroCuenta = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa el número de cuenta: ");
            entradaValida = int.TryParse(Console.ReadLine(), out numeroCuenta);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double saldoActual = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el saldo actual: ");
            entradaValida = double.TryParse(Console.ReadLine(), out saldoActual);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool cuentaActiva = false;
        entradaValida = false;
        do
        {
            Console.Write("¿La cuenta está activa? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out cuentaActiva);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        char tipoCuenta = ' ';
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el tipo de cuenta  (A=ahorro, C=cheques): en MAYUSCULA ");
            string tipoCuentaStre = Console.ReadLine();
            entradaValida = char.TryParse(tipoCuentaStre, out tipoCuenta);
            if (!entradaValida || (tipoCuenta != 'A' && tipoCuenta != 'C'))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingresa 'A' o 'C'. en MAYUSCULA");
                Console.WriteLine("Presiona cualquier tecla para reintentar...");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("--- 8. Simulador bancario ---");
                Console.WriteLine($"Cliente: {nombreCliente}");
                Console.WriteLine($"Número de cuenta: {numeroCuenta}");
                Console.WriteLine($"Saldo actual: {saldoActual:C}");
                Console.WriteLine($"Cuenta activa: {cuentaActiva}");
                entradaValida = false;
            }
        } while (!entradaValida);

        string estadoCuenta = cuentaActiva ? "Activa" : "Inactiva";
        string tipoCuentaStr = (tipoCuenta == 'A') ? "Ahorro" : "Cheques";

        Console.WriteLine("\n--- Resumen del Estado de Cuenta ---");
        Console.WriteLine($"Cliente: {nombreCliente}");
        Console.WriteLine($"Número de cuenta: {numeroCuenta}");
        Console.WriteLine($"Saldo actual: {saldoActual:C}");
        Console.WriteLine($"Estado: {estadoCuenta}");
        Console.WriteLine($"Tipo de cuenta: {tipoCuentaStr}");
    }

    static void EjecutarAgendaTelefonica()
    {
        Console.Clear();
        Console.WriteLine("--- 9. Agenda telefónica simple ---");

        Console.Write("Ingresa el nombre del contacto: ");
        string nombre = Console.ReadLine();

        long numeroTelefono = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa el número telefónico (sin guiones): ");
            entradaValida = long.TryParse(Console.ReadLine(), out numeroTelefono);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int edad = 0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la edad: ");
            entradaValida = int.TryParse(Console.ReadLine(), out edad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        float peso = 0.0f;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el peso en kg: ");
            entradaValida = float.TryParse(Console.ReadLine(), out peso);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool contactoEmergencia = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Es contacto de emergencia? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out contactoEmergencia);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        Console.WriteLine("\n--- Ficha de Contacto ---");
        Console.WriteLine($"Nombre: {nombre}");
        Console.WriteLine($"Número de teléfono: {numeroTelefono}");
        Console.WriteLine($"Edad: {edad} años");
        Console.WriteLine($"Peso: {peso:F1} kg");
        Console.WriteLine($"Contacto de emergencia: {contactoEmergencia}");
    }

    static void EjecutarFacturaBasica()
    {
        Console.Clear();
        Console.WriteLine("--- 10. Factura básica ---");

        Console.Write("Ingresa el nombre del cliente: ");
        string nombreCliente = Console.ReadLine();

        int codigoProducto = 0;
        bool entradaValida = false;
        do
        {
            Console.Write("Ingresa el código del producto: ");
            entradaValida = int.TryParse(Console.ReadLine(), out codigoProducto);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double precioUnitario = 0.0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa el precio unitario: ");
            entradaValida = double.TryParse(Console.ReadLine(), out precioUnitario);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        int cantidad = 0;
        entradaValida = false;
        do
        {
            Console.Write("Ingresa la cantidad comprada: ");
            entradaValida = int.TryParse(Console.ReadLine(), out cantidad);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        bool tieneDescuento = false;
        entradaValida = false;
        do
        {
            Console.Write("¿Tiene descuento aplicado? (true/false): ");
            entradaValida = bool.TryParse(Console.ReadLine(), out tieneDescuento);
            if (!entradaValida) MostrarMensajeError();
        } while (!entradaValida);

        double subtotal = precioUnitario * cantidad;
        double descuento = tieneDescuento ? subtotal * 0.10 : 0.0;
        double totalPagar = subtotal - descuento;

        Console.WriteLine("\n--- Factura ---");
        Console.WriteLine($"Cliente: {nombreCliente}");
        Console.WriteLine($"Código del producto: {codigoProducto}");
        Console.WriteLine($"Precio unitario: {precioUnitario:C}");
        Console.WriteLine($"Cantidad: {cantidad}");
        Console.WriteLine($"Subtotal: {subtotal:C}");
        Console.WriteLine($"Descuento aplicado: {descuento:C}");
        Console.WriteLine("-------------------------");
        Console.WriteLine($"Total a pagar: {totalPagar:C}");
    }
}