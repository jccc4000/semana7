
using System.ComponentModel.DataAnnotations;

class Programan
{
    static void Main(string[] args)
    {
        //ejemploSinEstructura();
        //ejemplo01();
        //ejemplo02();
        //ejemplo03();
        //ejemplo04();

        //ejemplo05();




        //validar();
        //validar2();
        //validar3();

        //uso_continue();
        //uso_break();


        //Lab01();
        //Lab02();
        //Lab03();

        //while (condicion)
        //{
        //    // Código a ejecutar mientras la condición sea verdadera.
        //}


        //do
        //{
        //    // Código a ejecutar al menos una vez.
        //} while (condicion);

        //Console.ReadKey();


    }


    static void ejemploSinEstructura()
    {
        Console.WriteLine("Estructuras repetitivas :  do while");
        Console.WriteLine("====================================");
        Console.WriteLine("Múltiplos de 5 entre 0 y 30:");

        //0,5,10,15,20,25,30
        int x = 0;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);
        x = x + 5;

        if (x <= 30) Console.WriteLine(x);

        Console.WriteLine("Presione cualquier tecla para salir...");
        Console.ReadKey();
    }

    static void ejemplo01()
    {
        //Multiplos de 5 entre el rango de 0 - 30
        //=========
        Console.WriteLine("Múltiplos de 5 entre 0 y 30:");

        int i = 0;
        do
        {
            Console.WriteLine(i);
            i += 5;

        } while (i <= 30); // Condición para continuar el bucle
    }

    static void ejemplo02()
    {
        int numero;
        int suma = 0;

        do
        {
            Console.Write("Ingrese un número (0 para terminar): ");
            numero = int.Parse(Console.ReadLine());

            suma += numero;

        } while (numero != 0); // El bucle continúa hasta que el número ingresado sea 0

        // Mostrar el resultado de la suma
        Console.WriteLine($"La suma total de los números ingresados es: {suma}");

    }

    static void ejemplo03()
    {
        int numero;
        int suma = 0;
        int contador = 0;
        do
        {
            Console.Write("Ingrese un número (0 para terminar): ");
            numero = int.Parse(Console.ReadLine());

            if (numero != 0)
            {
                suma += numero; // Sumar el número ingresado
                contador++; // Contar la cantidad de números ingresados
            }

        } while (numero != 0); // El bucle continúa hasta que el número ingresado sea 0

        // Verificar si se ingresaron números para evitar la división por 0
        if (contador > 0)
        {
            double promedio = (double)suma / contador; // Calcular el promedio
            Console.WriteLine($"El promedio de los números ingresados es: {promedio}");
        }
        else
        {
            Console.WriteLine("No se ingresaron números para calcular el promedio.");
        }
    }

    static void ejemplo04()
    {
        int numero;

        do
        {
            Console.Write("Ingrese un número entre 0 y 999 (0 para salir): ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out numero))
            {
                if (numero < 0 || numero > 999)
                {
                    Console.WriteLine("Número fuera del rango. Intente de nuevo.");
                }
                else if (numero != 0)
                {
                    // Determinar cuántos dígitos tiene el número
                    int cantidadDigitos = numero.ToString().Length;

                    Console.WriteLine($"El número {numero} tiene {cantidadDigitos} dígitos.");
                }
            }
            else
            {
                // Si la conversión falla, muestra un mensaje de error
                numero = -1;
                Console.WriteLine("No se ingresó un número válido. Intente de nuevo.");
            }

        } while (numero != 0); // Finaliza cuando el número es 0

        Console.WriteLine("Programa finalizado.");

    }

    static void ejemplo05()
    {

        string contraseñaCorrecta = "admin";
        string ingresoUsuario = "";

        while (ingresoUsuario != contraseñaCorrecta)
        {
            Console.Write("Ingrese su contraseña: ");
            ingresoUsuario = Console.ReadLine();
        }

        Console.WriteLine("¡Acceso concedido!");
    }

    static void ejemplo06()
    {
        int numero;
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        Console.WriteLine("Ingrese números enteros (999 para terminar):");

        Console.Write("Número: ");
        numero = int.Parse(Console.ReadLine());

        while (numero != 999)
        {
            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                ceros++;
            }

            Console.Write("Número: ");
            numero = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("\nResumen de resultados:");
        Console.WriteLine($"Números positivos: {positivos}");
        Console.WriteLine($"Números negativos: {negativos}");
        Console.WriteLine($"Ceros: {ceros}");
    }

    /*
        El método.TryParse en C# se utiliza para convertir cadenas de texto (strings) en valores numéricos 
        o de otros tipos (como int, decimal, double, etc.) de forma segura, 
        evitando errores si la conversión falla.

        bool resultado = Tipo.TryParse(cadena, out variable);

        parametros:
        ============
        - cadena: es el string que se quiere convertir.
        - out variable: es la variable donde se guardará el valor convertido si la conversión es exitosa.
        - Devuelve true o false dependiendo de si la conversión fue exitosa o no.


        // Esto lanza una excepción (FormatException)
        int numero = int.Parse("abc"); 

        // exito = false, sin excepción
        bool exito = int.TryParse("abc", out int numero); 

    */



    static void validar()
    {
        string userInput;

        while (true)
        {
            Console.Write("Ingrese un numero positivo ");
            userInput = Console.ReadLine();
            if (int.TryParse(userInput, out int number) && number > 0)
            {
                Console.WriteLine($"Numero entero: {number}");
                break;
            }
            else
            {
                Console.WriteLine("Invalido. Ingrese otra vez.");
            }
        }
    }

    static void validar2()
    {

        int edad = 0;
        double salario = 0.0;
        bool entradaValida;

        do
        {
            Console.Write("Ingrese su edad (entero): ");

            entradaValida = int.TryParse(Console.ReadLine(), out edad);

            if (!entradaValida || edad < 0)
            {
                Console.WriteLine("Edad no válida. Intente nuevamente.");
                continue;
            }

            Console.Write("Ingrese su salario (decimal): ");
            entradaValida = double.TryParse(Console.ReadLine(), out salario);

            if (!entradaValida || salario < 0)
            {
                Console.WriteLine("Salario no válido. Intente nuevamente.");
                entradaValida = false; // Reinicia el ciclo
            }

        } while (!entradaValida);

        Console.WriteLine($"Edad: {edad}, Salario: {salario}");
    }

    static void validar3()
    {

        int aprobados = 0;
        int desaprobados = 0;
        int exonerados = 0;
        int cantidad = 0;

        // Validar que el usuario ingrese un número entero positivo
        while (true)
        {
            Console.Write("¿Cuántos alumnos van a rendir el examen final? ");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out cantidad) && cantidad > 0)
            {
                break; // Entrada válida, salir del ciclo
            }
            else
            {
                Console.WriteLine("Entrada inválida. Por favor, ingrese un número entero positivo.");
            }
        }

        // Solicitar las notas de cada alumno
        for (int i = 1; i <= cantidad; i++)
        {
            Console.Write($"Ingrese la nota final del alumno {i} (de 0 a 20): ");
            int nota;

            // Validar que el usuario ingrese una nota válida dentro del rango 0-20
            while (!int.TryParse(Console.ReadLine(), out nota) || nota < 0 || nota > 20)
            {
                Console.WriteLine("Entrada inválida. Por favor, ingrese una nota entre 0 y 20.");
            }

            // Clasificar la nota del alumno
            if (nota >= 18)
            {
                exonerados++;
                Console.WriteLine("El alumno ha sido exonerado.");
            }
            else if (nota >= 10)
            {
                aprobados++;
                Console.WriteLine("El alumno está aprobado.");
            }
            else
            {
                desaprobados++;
                Console.WriteLine("El alumno ha desaprobado.");
            }
        }

        // Imprimir el resumen de resultados
        Console.WriteLine("\nResumen de resultados:");
        Console.WriteLine($"Alumnos aprobados: {aprobados}");
        Console.WriteLine($"Alumnos desaprobados: {desaprobados}");
        Console.WriteLine($"Alumnos exonerados: {exonerados}");
    }



    static void uso_continue()
    {
        //for:
        for (int j = 1; j <= 5; j++)
        {
            if (j == 3)
                continue; // se salta el 3

            Console.WriteLine(j); // Imprime 1, 2, 4, 5
        }


        //while:
        int i = 0;
        while (i < 5)
        {
            i++;
            if (i == 3)
                continue; // se salta el 3

            Console.WriteLine(i); // Imprime 1, 2, 4, 5
        }

        //do ...while:
        int k = 0;
        do
        {
            k++;
            if (k == 3)
                continue; // se salta el 3 (pero cuidado con bucles infinitos si no se controla bien)

            Console.WriteLine(k); // Imprime 1, 2, 4, 5
        } while (k < 5);

    }

    static void uso_break()
    {

        //En un for:
        for (int i = 1; i <= 5; i++)
        {
            if (i == 3)
                break; // Termina el bucle cuando i es 3

            Console.WriteLine(i); // Imprime 1, 2
        }



        //En un while:
        int j = 1;
        while (j <= 5)
        {
            if (j == 3)
                break;

            Console.WriteLine(j); // Imprime 1, 2
            j++;
        }


        //En un do ...while:
        int k = 1;
        do
        {
            if (k == 3)
                break;

            Console.WriteLine(k); // Imprime 1, 2
            k++;
        } while (k <= 5);


    }

    static void Lab01()
    {
        int cuposDisponibles = 3;

        while (cuposDisponibles > 0)
        {
            Console.Write("Ingrese el nombre del estudiante (o escriba 'salir' para terminar): ");
            string nombre = Console.ReadLine();

            if (nombre.ToLower() == "salir")
            {
                Console.WriteLine("Proceso finalizado por el usuario.");
                break;
            }

            Console.Write("Ingrese la edad del estudiante: ");
            string edadTexto = Console.ReadLine();
            int edad;

            if (!int.TryParse(edadTexto, out edad))
            {
                Console.WriteLine("Edad inválida. Intente de nuevo.");
                continue;
            }

            if (edad >= 16)
            {
                Console.WriteLine($"Estudiante '{nombre}' registrado correctamente.");
                cuposDisponibles--;
                Console.WriteLine($"Cupos restantes: {cuposDisponibles}");
            }
            else
            {
                Console.WriteLine("El estudiante debe tener al menos 16 años para matricularse.");
            }
        }

        if (cuposDisponibles == 0)
        {
            Console.WriteLine("Ya no hay cupos disponibles.");
        }

        Console.WriteLine("Fin del proceso de matrícula.");
    }

    static void Lab02()
    {
        int opcion = 0;

        while (opcion != 5)
        {
            Console.WriteLine("\n=== Menú de Operaciones ===");
            Console.WriteLine("1) Sumar");
            Console.WriteLine("2) Restar");
            Console.WriteLine("3) Multiplicar");
            Console.WriteLine("4) Dividir");
            Console.WriteLine("5) Salir");
            Console.Write("Seleccione una opción (1-5): ");

            string entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out opcion))
            {
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
                continue;
            }

            if (opcion >= 1 && opcion <= 4)
            {
                Console.Write("Ingrese el primer número: ");
                int num1 = int.Parse(Console.ReadLine());

                Console.Write("Ingrese el segundo número: ");
                int num2 = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine($"Resultado: {num1 + num2}");
                        break;
                    case 2:
                        Console.WriteLine($"Resultado: {num1 - num2}");
                        break;
                    case 3:
                        Console.WriteLine($"Resultado: {num1 * num2}");
                        break;
                    case 4:
                        if (num2 != 0)
                        {
                            Console.WriteLine($"Resultado: {(double)num1 / num2}");
                        }
                        else
                        {
                            Console.WriteLine("No se puede dividir entre cero.");
                        }
                        break;
                }
            }
            else if (opcion == 5)
            {
                Console.WriteLine("Saliendo del programa...");
            }
            else
            {
                Console.WriteLine("Opción inválida. Intente nuevamente.");
            }
        }
    }

    static void Lab03()
    {
        Random random = new Random();
        bool hayGanador = false;

        while (!hayGanador)
        {
            Console.Write("Elija piedra, papel o tijera: ");
            string opcionUsuario = Console.ReadLine().ToLower();

            int eleccionUsuario = 0;

            // Asignar número según la opción del usuario
            if (opcionUsuario == "piedra")
                eleccionUsuario = 1;
            else if (opcionUsuario == "papel")
                eleccionUsuario = 2;
            else if (opcionUsuario == "tijera")
                eleccionUsuario = 3;
            else
            {
                Console.WriteLine("Opción no válida. Intente nuevamente.");
                continue;
            }

            int eleccionComputadora = random.Next(1, 4); // 1 a 3
            string opcionComputadora = "";

            // Convertir la elección numérica de la computadora a texto
            if (eleccionComputadora == 1)
                opcionComputadora = "piedra";
            else if (eleccionComputadora == 2)
                opcionComputadora = "papel";
            else
                opcionComputadora = "tijera";

            Console.WriteLine($"El programa seleccionó {opcionComputadora}.");

            // Evaluar el resultado
            if (eleccionUsuario == eleccionComputadora)
            {
                Console.WriteLine("Resultado: ¡Empate! Vuelva a intentarlo.\n");
            }
            else if ((eleccionUsuario == 1 && eleccionComputadora == 3) || // piedra gana a tijera
                     (eleccionUsuario == 2 && eleccionComputadora == 1) || // papel gana a piedra
                     (eleccionUsuario == 3 && eleccionComputadora == 2))   // tijera gana a papel
            {
                Console.WriteLine("Resultado: ¡Felicidades! Usted ha ganado.\n");
                hayGanador = true;
            }
            else
            {
                Console.WriteLine("Resultado: Lo siento, la computadora ha ganado. Vuelva a intentarlo.\n");
            }
        }
    }

}





