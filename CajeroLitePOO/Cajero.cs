using System;  // Importa el espacio de nombres 'System' para poder usar la consola y otras clases básicas del sistema.

namespace CajeroLitePOO  // Define el espacio de nombres del proyecto. Sirve para agrupar las clases y evitar conflictos de nombres.
{
    // CLASE: Cajero
    // Representa el funcionamiento principal del cajero automático.
    // Es la clase que coordina las acciones entre el usuario, la cuenta
    // y las utilidades.
    //
    // Principios de POO aplicados:
    // - ENCAPSULAMIENTO: protege los datos internos (usuarioActivo).
    // - ABSTRACCIÓN: representa el cajero de forma simple para el usuario.
    public class Cajero
    {
        // ATRIBUTO PRIVADO: usuarioActivo

        // Almacena el objeto del tipo Usuario que ha iniciado sesión.
        // Es privado porque no debe modificarse directamente desde fuera
        // de la clase, solo a través de los métodos del cajero.
        private Usuario usuarioActivo;

        // MÉTODO: IniciarSesion
        // Este método inicia la sesión del usuario en el cajero.
        // Solicita el PIN y valida el acceso antes de permitir el uso del menú.
        public void IniciarSesion(Usuario usuario)
        {
            Console.Clear();  // Limpia la pantalla de la consola para mostrar una interfaz más limpia.
            Console.WriteLine("=== Bienvenido al CajeroLitePOO ===");  // Muestra un mensaje de bienvenida.
            Console.Write("Ingrese su PIN: ");  // Pide al usuario que escriba su PIN.

            int pin = int.Parse(Console.ReadLine());  // Lee lo que el usuario escribe, lo convierte a número entero y lo guarda en 'pin'.

            // Se llama al método ValidarAcceso() del objeto Usuario.
            // Si devuelve true, el PIN es correcto y se guarda al usuario como activo.
            if (usuario.ValidarAcceso(pin))
            {
                usuarioActivo = usuario;  // Guarda el usuario autenticado en la variable privada.
                MostrarMenu();  // Llama al método privado que muestra el menú principal del cajero.
            }
            else
            {
                Console.WriteLine("PIN incorrecto. Intente de nuevo.");  // Si el PIN no coincide, muestra un mensaje de error.
            }
        }
        // MÉTODO PRIVADO: MostrarMenu
        // Este método se encarga de mostrar el menú principal del cajero.
        // Contiene las opciones para consultar saldo, depositar, retirar dinero,
        // cambiar el PIN o salir del sistema.
        //
        // Principio de POO aplicado:
        // - ENCAPSULAMIENTO: Solo el cajero controla qué opciones se pueden ejecutar.
        // - ABSTRACCIÓN: Simplifica el uso para el usuario, sin mostrar detalles técnicos.
        private void MostrarMenu()
        {
            int opcion = 0;  // Variable que almacenará la opción seleccionada por el usuario.

            do  // Inicia un ciclo que se repetirá hasta que el usuario elija la opción de salir (5).
            {
                Console.Clear();  // Limpia la consola antes de mostrar el menú nuevamente.
                Console.WriteLine($"Bienvenido, {usuarioActivo.Nombre}");  // Muestra el nombre del usuario que inició sesión.
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar dinero");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");  // Solicita al usuario que elija una opción del menú.

                opcion = int.Parse(Console.ReadLine());  // Lee la opción ingresada por el usuario y la convierte a entero.

                // ESTRUCTURA DE CONTROL: switch
                // Evalúa el valor de 'opcion' y ejecuta el bloque de código
                // correspondiente a la elección del usuario.

                switch (opcion)
                {
                    case 1:
                        // Llama al método ConsultarSaldo() de la cuenta del usuario.
                        usuarioActivo.Cuenta.ConsultarSaldo();
                        break;

                    case 2:
                        // Pide al usuario un monto válido mediante el método ValidarMonto()
                        // y luego llama al método Depositar() de la cuenta.
                        double deposito = Utilidades.ValidarMonto("Ingrese el monto a depositar: ");
                        usuarioActivo.Cuenta.Depositar(deposito);
                        break;

                    case 3:
                        // Solicita un monto válido para retiro y luego llama al método Retirar().
                        double retiro = Utilidades.ValidarMonto("Ingrese el monto a retirar: ");
                        usuarioActivo.Cuenta.Retirar(retiro);
                        break;

                    case 4:
                        // Permite cambiar el PIN actual del usuario por uno nuevo.
                        Console.Write("Ingrese nuevo PIN (4 dígitos): ");
                        int nuevoPin = int.Parse(Console.ReadLine());
                        usuarioActivo.CambiarPin(nuevoPin);
                        break;

                    case 5:
                        // Muestra un mensaje de despedida y termina el ciclo.
                        Console.WriteLine("Gracias por usar CajeroLitePOO. ¡Hasta pronto!");
                        break;

                    default:
                        // Si el usuario escribe una opción no válida, muestra un mensaje de error.
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                // Esta parte evita que el menú desaparezca inmediatamente.
                // Espera a que el usuario presione una tecla antes de continuar.
                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();  // Espera a que el usuario presione una tecla.
                }

            } while (opcion != 5);  // Se repite mientras el usuario no elija "Salir".
        }
    }
}
