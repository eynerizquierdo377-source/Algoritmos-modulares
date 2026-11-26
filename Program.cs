using System;

class Program
{
    // METODO PRINCIPAL

    static void Main(string[] args)
    {
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== MENU PRINCIPAL =====");
            Console.WriteLine("1. Sistema de turnos IPS");
            Console.WriteLine("2. Inventario de cafeteria");
            Console.WriteLine("3. Control academico");
            Console.WriteLine("4. Salir");

            opcion = LeerEnteroRango("Seleccione una opcion: ", 1, 4);

            switch (opcion)
            {
                case 1:
                    SistemaIPS();
                    break;

                case 2:
                    SistemaInventario();
                    break;

                case 3:
                    SistemaAcademico();
                    break;

                case 4:
                    Console.WriteLine("Programa finalizado.");
                    break;
            }

        } while (opcion != 4);
    }

    // CASO 1: SISTEMA IPS 

    static void SistemaIPS()
    {
        const int MAX = 30;

        string[] documentos = new string[MAX];
        string[] nombres = new string[MAX];
        string[] tipos = new string[MAX];

        // Columna 0: edad
        // Columna 1: prioridad
        int[,] datos = new int[MAX, 2];

        int cantidad = 0;
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== SISTEMA IPS =====");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Mostrar pacientes");
            Console.WriteLine("3. Buscar paciente");
            Console.WriteLine("4. Contar por tipo de atencion");
            Console.WriteLine("5. Mostrar mayor prioridad");
            Console.WriteLine("6. Volver al menu principal");

            opcion = LeerEnteroRango("Seleccione: ", 1, 6);

            switch (opcion)
            {
                case 1:
                    RegistrarPaciente(documentos, nombres,
                        tipos, datos, ref cantidad);
                    break;

                case 2:
                    MostrarPacientes(documentos, nombres,
                        tipos, datos, cantidad);
                    break;

                case 3:
                    BuscarPaciente(documentos, nombres,
                        tipos, datos, cantidad);
                    break;

                case 4:
                    ContarPorTipo(tipos, cantidad);
                    break;

                case 5:
                    MostrarMayorPrioridad(documentos, nombres,
                        tipos, datos, cantidad);
                    break;
            }

            if (opcion != 6)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 6);
    }

    static void RegistrarPaciente(
        string[] documentos,
        string[] nombres,
        string[] tipos,
        int[,] datos,
        ref int cantidad)
    {
        if (cantidad >= documentos.Length)
        {
            Console.WriteLine("No hay cupos disponibles.");
            return;
        }

        string documento;

        do
        {
            documento = LeerTextoNoVacio("Numero de documento: ");

            if (BuscarIndiceDocumento(documentos, cantidad, documento) != -1)
            {
                Console.WriteLine("El documento ya esta registrado.");
                documento = "";
            }

        } while (documento == "");

        string nombre = LeerTextoNoVacio("Nombre completo: ");

        int edad = LeerEnteroRango("Edad: ", 0, 120);

        Console.WriteLine("\nTIPO DE ATENCION");
        Console.WriteLine("1. Urgencias");
        Console.WriteLine("2. Consulta General");
        Console.WriteLine("3. Prioritaria");

        int tipo = LeerEnteroRango("Seleccione: ", 1, 3);

        switch (tipo)
        {
            case 1:
                tipos[cantidad] = "Urgencias";
                break;

            case 2:
                tipos[cantidad] = "Consulta General";
                break;

            case 3:
                tipos[cantidad] = "Prioritaria";
                break;
        }

        int prioridad = LeerEnteroRango(
            "Nivel de prioridad (1 a 5): ", 1, 5);

        documentos[cantidad] = documento;
        nombres[cantidad] = nombre;
        datos[cantidad, 0] = edad;
        datos[cantidad, 1] = prioridad;

        cantidad++;

        Console.WriteLine("Paciente registrado correctamente.");
    }

    static void MostrarPacientes(
        string[] documentos,
        string[] nombres,
        string[] tipos,
        int[,] datos,
        int cantidad)
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine("\nPaciente " + (i + 1));
            Console.WriteLine("Documento: " + documentos[i]);
            Console.WriteLine("Nombre: " + nombres[i]);
            Console.WriteLine("Edad: " + datos[i, 0]);
            Console.WriteLine("Atencion: " + tipos[i]);
            Console.WriteLine("Prioridad: " + datos[i, 1]);
        }
    }

    static void BuscarPaciente(
        string[] documentos,
        string[] nombres,
        string[] tipos,
        int[,] datos,
        int cantidad)
    {
        string documento = LeerTextoNoVacio(
            "Ingrese el documento que desea buscar: ");

        int posicion = BuscarIndiceDocumento(
            documentos, cantidad, documento);

        if (posicion == -1)
        {
            Console.WriteLine("Paciente no encontrado.");
        }
        else
        {
            Console.WriteLine("\nPACIENTE ENCONTRADO");
            Console.WriteLine("Documento: " + documentos[posicion]);
            Console.WriteLine("Nombre: " + nombres[posicion]);
            Console.WriteLine("Edad: " + datos[posicion, 0]);
            Console.WriteLine("Atencion: " + tipos[posicion]);
            Console.WriteLine("Prioridad: " + datos[posicion, 1]);
        }
    }

    static void ContarPorTipo(string[] tipos, int cantidad)
    {
        string[] categorias =
        {
            "Urgencias",
            "Consulta General",
            "Prioritaria"
        };

        for (int i = 0; i < categorias.Length; i++)
        {
            int contador = 0;

            for (int j = 0; j < cantidad; j++)
            {
                if (tipos[j] == categorias[i])
                {
                    contador++;
                }
            }

            Console.WriteLine(categorias[i] + ": " + contador);
        }
    }

    static void MostrarMayorPrioridad(
        string[] documentos,
        string[] nombres,
        string[] tipos,
        int[,] datos,
        int cantidad)
    {
        if (cantidad == 0)
        {
            Console.WriteLine("No hay pacientes registrados.");
            return;
        }

        int prioridadMayor = datos[0, 1];

        for (int i = 1; i < cantidad; i++)
        {
            if (datos[i, 1] > prioridadMayor)
            {
                prioridadMayor = datos[i, 1];
            }
        }

        Console.WriteLine("\nPACIENTES CON MAYOR PRIORIDAD");

        for (int i = 0; i < cantidad; i++)
        {
            if (datos[i, 1] == prioridadMayor)
            {
                Console.WriteLine("Nombre: " + nombres[i]);
                Console.WriteLine("Documento: " + documentos[i]);
                Console.WriteLine("Atencion: " + tipos[i]);
                Console.WriteLine("Prioridad: " + datos[i, 1]);
            }
        }
    }

    static int BuscarIndiceDocumento(
        string[] documentos,
        int cantidad,
        string documento)
    {
        for (int i = 0; i < cantidad; i++)
        {
            if (documentos[i].Equals(
                documento.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    // CASO 2: INVENTARIO DE CAFETERIA

    static void SistemaInventario()
    {
        const int MAX = 20;

        string[] codigos = new string[MAX];
        string[] nombres = new string[MAX];
        string[] categorias = new string[MAX];

        double[] precios = new double[MAX];
        int[] cantidades = new int[MAX];
        int[] unidadesVendidas = new int[MAX];

        int cantidadProductos = 0;
        double totalVentas = 0;
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== INVENTARIO DE CAFETERIA =====");
            Console.WriteLine("1. Registrar producto");
            Console.WriteLine("2. Realizar venta");
            Console.WriteLine("3. Mostrar inventario");
            Console.WriteLine("4. Mostrar productos agotados");
            Console.WriteLine("5. Consultar total vendido del dia");
            Console.WriteLine("6. Volver al menu principal");

            opcion = LeerEnteroRango("Seleccione: ", 1, 6);

            switch (opcion)
            {
                case 1:
                    RegistrarProducto(codigos, nombres, categorias,
                        precios, cantidades, ref cantidadProductos);
                    break;

                case 2:
                    RealizarVenta(codigos, nombres, precios,
                        cantidades, unidadesVendidas,
                        cantidadProductos, ref totalVentas);
                    break;

                case 3:
                    MostrarInventario(codigos, nombres, categorias,
                        precios, cantidades, cantidadProductos);
                    break;

                case 4:
                    MostrarAgotados(codigos, nombres,
                        cantidades, cantidadProductos);
                    break;

                case 5:
                    MostrarTotalVentas(totalVentas);
                    break;
            }

            if (opcion != 6)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 6);
    }

    static void RegistrarProducto(
        string[] codigos,
        string[] nombres,
        string[] categorias,
        double[] precios,
        int[] cantidades,
        ref int cantidadProductos)
    {
        if (cantidadProductos >= codigos.Length)
        {
            Console.WriteLine("Inventario lleno.");
            return;
        }

        string codigo;

        do
        {
            codigo = LeerTextoNoVacio("Codigo del producto: ");

            if (BuscarIndiceProducto(codigos,
                cantidadProductos, codigo) != -1)
            {
                Console.WriteLine("El codigo ya existe.");
                codigo = "";
            }

        } while (codigo == "");

        string nombre = LeerTextoNoVacio("Nombre del producto: ");

        double precio = LeerDoubleRango(
            "Precio unitario: ", 0.01, 100000000);

        int cantidad = LeerEnteroRango(
            "Cantidad disponible: ", 0, 100000);

        Console.WriteLine("\nCATEGORIA");
        Console.WriteLine("1. Bebidas");
        Console.WriteLine("2. Panaderia");
        Console.WriteLine("3. Snacks");

        int categoria = LeerEnteroRango("Seleccione: ", 1, 3);

        switch (categoria)
        {
            case 1:
                categorias[cantidadProductos] = "Bebidas";
                break;

            case 2:
                categorias[cantidadProductos] = "Panaderia";
                break;

            case 3:
                categorias[cantidadProductos] = "Snacks";
                break;
        }

        codigos[cantidadProductos] = codigo;
        nombres[cantidadProductos] = nombre;
        precios[cantidadProductos] = precio;
        cantidades[cantidadProductos] = cantidad;

        cantidadProductos++;

        Console.WriteLine("Producto registrado correctamente.");
    }

    static void RealizarVenta(
        string[] codigos,
        string[] nombres,
        double[] precios,
        int[] cantidades,
        int[] unidadesVendidas,
        int cantidadProductos,
        ref double totalVentas)
    {
        if (cantidadProductos == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        string codigo = LeerTextoNoVacio(
            "Ingrese el codigo del producto: ");

        int posicion = BuscarIndiceProducto(
            codigos, cantidadProductos, codigo);

        if (posicion == -1)
        {
            Console.WriteLine("Producto no encontrado.");
            return;
        }

        Console.WriteLine("Producto: " + nombres[posicion]);
        Console.WriteLine("Precio: " + precios[posicion]);
        Console.WriteLine("Existencias: " + cantidades[posicion]);

        if (cantidades[posicion] == 0)
        {
            Console.WriteLine("Producto agotado.");
            return;
        }

        int unidades = LeerEnteroRango(
            "Cantidad que desea vender: ", 1, cantidades[posicion]);

        double subtotal = unidades * precios[posicion];

        cantidades[posicion] -= unidades;
        unidadesVendidas[posicion] += unidades;
        totalVentas += subtotal;

        Console.WriteLine("\nVENTA REALIZADA");
        Console.WriteLine("Producto: " + nombres[posicion]);
        Console.WriteLine("Unidades: " + unidades);
        Console.WriteLine("Total: " + subtotal.ToString("F2"));
    }

    static void MostrarInventario(
        string[] codigos,
        string[] nombres,
        string[] categorias,
        double[] precios,
        int[] cantidades,
        int cantidadProductos)
    {
        if (cantidadProductos == 0)
        {
            Console.WriteLine("No hay productos registrados.");
            return;
        }

        Console.WriteLine("\n===== INVENTARIO =====");

        for (int i = 0; i < cantidadProductos; i++)
        {
            Console.WriteLine("\nCodigo: " + codigos[i]);
            Console.WriteLine("Nombre: " + nombres[i]);
            Console.WriteLine("Categoria: " + categorias[i]);
            Console.WriteLine("Precio: " + precios[i].ToString("F2"));
            Console.WriteLine("Existencias: " + cantidades[i]);
        }
    }

    static void MostrarAgotados(
        string[] codigos,
        string[] nombres,
        int[] cantidades,
        int cantidadProductos)
    {
        bool encontrado = false;

        for (int i = 0; i < cantidadProductos; i++)
        {
            if (cantidades[i] == 0)
            {
                Console.WriteLine("Codigo: " + codigos[i]);
                Console.WriteLine("Producto: " + nombres[i]);

                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No hay productos agotados.");
        }
    }

    static void MostrarTotalVentas(double totalVentas)
    {
        Console.WriteLine("\n===== TOTAL DE VENTAS =====");
        Console.WriteLine("Total vendido: $" +
            totalVentas.ToString("F2"));
    }

    static int BuscarIndiceProducto(
        string[] codigos,
        int cantidadProductos,
        string codigo)
    {
        for (int i = 0; i < cantidadProductos; i++)
        {
            if (codigos[i].Equals(
                codigo.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    // CASO 3: CONTROL ACADEMICO

    static void SistemaAcademico()
    {
        const int MAX = 25;

        string[] codigos = new string[MAX];
        string[] nombres = new string[MAX];
        double[] asistencia = new double[MAX];

        // Matriz: tres notas parciales por estudiante
        double[,] notas = new double[MAX, 3];

        int cantidadEstudiantes = 0;
        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("===== CONTROL ACADEMICO =====");
            Console.WriteLine("1. Registrar estudiante");
            Console.WriteLine("2. Mostrar estudiantes y definitivas");
            Console.WriteLine("3. Consultar promedio general");
            Console.WriteLine("4. Identificar mejor y peor promedio");
            Console.WriteLine("5. Volver al menu principal");

            opcion = LeerEnteroRango("Seleccione: ", 1, 5);

            switch (opcion)
            {
                case 1:
                    RegistrarEstudiante(codigos, nombres,
                        notas, asistencia, ref cantidadEstudiantes);
                    break;

                case 2:
                    MostrarEstudiantes(codigos, nombres,
                        notas, asistencia, cantidadEstudiantes);
                    break;

                case 3:
                    MostrarPromedioGrupo(notas, cantidadEstudiantes);
                    break;

                case 4:
                    MostrarMejorYPeor(codigos, nombres,
                        notas, cantidadEstudiantes);
                    break;
            }

            if (opcion != 5)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 5);
    }

    static void RegistrarEstudiante(
        string[] codigos,
        string[] nombres,
        double[,] notas,
        double[] asistencia,
        ref int cantidadEstudiantes)
    {
        if (cantidadEstudiantes >= codigos.Length)
        {
            Console.WriteLine("No hay espacio para mas estudiantes.");
            return;
        }

        string codigo;

        do
        {
            codigo = LeerTextoNoVacio(
                "Codigo del estudiante: ");

            if (BuscarIndiceEstudiante(
                codigos, cantidadEstudiantes, codigo) != -1)
            {
                Console.WriteLine("Este codigo ya esta registrado.");
                codigo = "";
            }

        } while (codigo == "");

        string nombre = LeerTextoNoVacio(
            "Nombre del estudiante: ");

        codigos[cantidadEstudiantes] = codigo;
        nombres[cantidadEstudiantes] = nombre;

        for (int j = 0; j < 3; j++)
        {
            notas[cantidadEstudiantes, j] =
                LeerDoubleRango(
                    "Nota parcial " + (j + 1) + " (0.0 a 5.0): ",
                    0.0, 5.0);
        }

        asistencia[cantidadEstudiantes] =
            LeerDoubleRango(
                "Porcentaje de asistencia (0 a 100): ",
                0, 100);

        cantidadEstudiantes++;

        Console.WriteLine("Estudiante registrado correctamente.");
    }

    static void MostrarEstudiantes(
        string[] codigos,
        string[] nombres,
        double[,] notas,
        double[] asistencia,
        int cantidadEstudiantes)
    {
        if (cantidadEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");
            return;
        }

        Console.WriteLine("\n===== LISTADO ACADEMICO =====");

        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            double definitiva = CalcularDefinitiva(notas, i);
            string estado = DeterminarEstado(definitiva);

            Console.WriteLine("\nCodigo: " + codigos[i]);
            Console.WriteLine("Nombre: " + nombres[i]);
            Console.WriteLine("Nota 1: " + notas[i, 0]);
            Console.WriteLine("Nota 2: " + notas[i, 1]);
            Console.WriteLine("Nota 3: " + notas[i, 2]);
            Console.WriteLine("Definitiva: " +
                definitiva.ToString("F2"));
            Console.WriteLine("Asistencia: " + asistencia[i] + "%");
            Console.WriteLine("Estado: " + estado);
        }
    }

    static double CalcularDefinitiva(
        double[,] notas, int posicion)
    {
        double definitiva =
            (notas[posicion, 0] +
             notas[posicion, 1] +
             notas[posicion, 2]) / 3.0;

        return definitiva;
    }

    static string DeterminarEstado(double definitiva)
    {
        if (definitiva >= 3.0)
        {
            return "Aprobado";
        }
        else if (definitiva >= 2.0)
        {
            return "Habilita";
        }
        else
        {
            return "Reprueba";
        }
    }

    static void MostrarPromedioGrupo(
        double[,] notas, int cantidadEstudiantes)
    {
        if (cantidadEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");
            return;
        }

        double suma = 0;

        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            suma += CalcularDefinitiva(notas, i);
        }

        double promedio = suma / cantidadEstudiantes;

        Console.WriteLine("Promedio general del grupo: " +
            promedio.ToString("F2"));
    }

    static void MostrarMejorYPeor(
        string[] codigos,
        string[] nombres,
        double[,] notas,
        int cantidadEstudiantes)
    {
        if (cantidadEstudiantes == 0)
        {
            Console.WriteLine("No hay estudiantes registrados.");
            return;
        }

        int posicionMejor = 0;
        int posicionPeor = 0;

        double mejorNota = CalcularDefinitiva(notas, 0);
        double peorNota = mejorNota;

        for (int i = 1; i < cantidadEstudiantes; i++)
        {
            double definitiva = CalcularDefinitiva(notas, i);

            if (definitiva > mejorNota)
            {
                mejorNota = definitiva;
                posicionMejor = i;
            }

            if (definitiva < peorNota)
            {
                peorNota = definitiva;
                posicionPeor = i;
            }
        }

        Console.WriteLine("\n===== MEJOR PROMEDIO =====");
        Console.WriteLine("Codigo: " + codigos[posicionMejor]);
        Console.WriteLine("Nombre: " + nombres[posicionMejor]);
        Console.WriteLine("Promedio: " + mejorNota.ToString("F2"));

        Console.WriteLine("\n===== PEOR PROMEDIO =====");
        Console.WriteLine("Codigo: " + codigos[posicionPeor]);
        Console.WriteLine("Nombre: " + nombres[posicionPeor]);
        Console.WriteLine("Promedio: " + peorNota.ToString("F2"));
    }

    static int BuscarIndiceEstudiante(
        string[] codigos,
        int cantidadEstudiantes,
        string codigo)
    {
        for (int i = 0; i < cantidadEstudiantes; i++)
        {
            if (codigos[i].Equals(
                codigo.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    // FUNCIONES GENERALES DE VALIDACION

    static int LeerEnteroRango(
        string mensaje, int minimo, int maximo)
    {
        int numero;

        Console.Write(mensaje);

        while (!int.TryParse(Console.ReadLine(), out numero)
            || numero < minimo || numero > maximo)
        {
            Console.Write("Valor incorrecto. Intente nuevamente: ");
        }

        return numero;
    }

    static double LeerDoubleRango(
        string mensaje, double minimo, double maximo)
    {
        double numero;

        Console.Write(mensaje);

        while (!double.TryParse(Console.ReadLine(), out numero)
            || numero < minimo || numero > maximo)
        {
            Console.Write("Valor incorrecto. Intente nuevamente: ");
        }

        return numero;
    }

    static string LeerTextoNoVacio(string mensaje)
    {
        string texto;

        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();

            if (texto == "")
            {
                Console.WriteLine("Este campo no puede estar vacio.");
            }

        } while (texto == "");

        return texto;
    }
}
