using System;
// Importa el espacio de nombres 'System' para poder usar funciones básicas,
// como Console.WriteLine(), Console.ReadKey(), etc.

namespace CajeroLitePOO
// Define el espacio de nombres general del proyecto. Sirve para mantener
// organizada la estructura del código y evitar conflictos de nombres entre clases.
{
    // CLASE: Cuenta
    // Representa la cuenta bancaria de un usuario.
    // Aquí se manejan las operaciones financieras: depósitos, retiros y consulta de saldo.
    //
    // Principios de POO aplicados:
    // - ENCAPSULAMIENTO: protege el acceso directo al saldo mediante propiedades.
    // - ABSTRACCIÓN: simplifica la interacción con la cuenta mostrando solo lo necesario.
    public class Cuenta
    {
        // PROPIEDAD: Saldo
        // Guarda el saldo actual de la cuenta.
        // Tiene un "get" público (puede leerse desde fuera de la clase)
        // y un "set" privado (solo puede modificarse desde dentro de esta clase).
        //
        // Esto es un ejemplo de **encapsulamiento**, ya que impide que
        // otras clases cambien el saldo directamente.
        public double Saldo { get; private set; }
        // CONSTRUCTOR: Cuenta(double saldoInicial)
        // Este método especial se ejecuta automáticamente cuando se crea
        // un nuevo objeto "Cuenta".
        // Permite asignar un saldo inicial al momento de crear la cuenta.
        //
        // Ejemplo:
        // Cuenta miCuenta = new Cuenta(50000);
        public Cuenta(double saldoInicial)
        {
            Saldo = saldoInicial;  // Se asigna el valor recibido al atributo Saldo.
        }
        // MÉTODO: Depositar(double monto)
        // Permite ingresar dinero a la cuenta, validando que el monto sea positivo.
        // Si el monto es válido, se suma al saldo actual.
        //
        // Principio POO:
        // - ABSTRACCIÓN: el usuario no ve los cálculos internos, solo usa "Depositar()".
        // - ENCAPSULAMIENTO: el saldo se modifica de forma controlada dentro de la clase.
        public void Depositar(double monto)
        {
            if (monto > 0)  // Verifica que el monto sea mayor a cero.
            {
                Saldo += monto;  // Suma el monto al saldo actual.
                Console.WriteLine($"Depósito exitoso. Nuevo saldo: {Saldo:C}");
                // Muestra un mensaje con el nuevo saldo formateado como moneda.
            }
            else
            {
                Console.WriteLine("El monto debe ser positivo.");
                // Si el monto no es válido, se muestra un mensaje de error.
            }
        }

        // MÉTODO: Retirar(double monto)

        // Permite retirar dinero de la cuenta, siempre que el monto sea válido
        // y no supere el saldo disponible.
        //
        // Principio POO:
        // - ENCAPSULAMIENTO: controla el acceso y las modificaciones al saldo.
        public void Retirar(double monto)
        {
            if (monto <= 0)  // Verifica que el monto sea mayor que cero.
            {
                Console.WriteLine("El monto debe ser positivo.");
            }
            else if (monto > Saldo)  // Comprueba si el monto excede el saldo.
            {
                Console.WriteLine("Saldo insuficiente.");
                // No permite retirar más de lo que hay disponible.
            }
            else
            {
                Saldo -= monto;  // Resta el monto del saldo actual.
                Console.WriteLine($"Retiro exitoso. Nuevo saldo: {Saldo:C}");
            }
        }


        // MÉTODO: ConsultarSaldo()
        // Muestra el saldo actual de la cuenta.
        // Este método no modifica el saldo, solo lo consulta.
        //
        // Principio POO:
        // - ABSTRACCIÓN: solo muestra información relevante al usuario.
        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo disponible: {Saldo:C}");
            // Muestra el saldo formateado en pesos colombianos (por ejemplo, $50,000.00)

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();  // Espera que el usuario presione una tecla antes de volver al menú.
        }
    }
}
