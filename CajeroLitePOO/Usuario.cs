using System;
// Importa el espacio de nombres 'System' que permite usar funcionalidades básicas
// como la consola (Console.WriteLine) y tipos de datos primitivos.

namespace CajeroLitePOO
// Define el espacio de nombres del proyecto para mantener la organización del código.
// Todas las clases relacionadas con el cajero estarán agrupadas aquí.
{
    // CLASE: Usuario
    // Representa a un usuario del cajero automático.
    // Contiene sus datos personales, su PIN y la cuenta asociada.
    //
    // Principios POO aplicados:
    // - ENCAPSULAMIENTO: protege el acceso al PIN.
    // - COMPOSICIÓN: contiene una instancia de la clase Cuenta.
    // - ABSTRACCIÓN: ofrece métodos simples para validar acceso y cambiar PIN.
    public class Usuario
    {
        // PROPIEDAD: IdUsuario
        // Identificador único del usuario.
        // Puede leerse y modificarse desde fuera de la clase.
        public int IdUsuario { get; set; }

        // PROPIEDAD: Pin
        // Almacena el PIN del usuario.
        // Solo puede leerse fuera de la clase (get público)
        // pero no modificarse directamente (set privado).
        // Esto evita cambios no controlados al PIN.
        //
        // Ejemplo de ENCAPSULAMIENTO.
        public int Pin { get; private set; }
        // PROPIEDAD: Nombre
        // Guarda el nombre del usuario.
        // Se puede leer y modificar libremente.
        public string Nombre { get; set; }

        // PROPIEDAD: Cuenta
        // Relación de COMPOSICIÓN: un usuario tiene una cuenta bancaria.
        // Contiene una instancia de la clase 'Cuenta', que maneja el saldo,
        // depósitos, retiros, etc.
        public Cuenta Cuenta { get; set; }
        // CONSTRUCTOR: Usuario(int idUsuario, int pin, string nombre, double saldoInicial)
        // Se ejecuta automáticamente al crear un nuevo objeto Usuario.
        // Inicializa los datos personales y la cuenta con un saldo inicial.
        //
        // Ejemplo de uso:
        // Usuario cliente1 = new Usuario(1, 1234, "Harold", 50000);
        //
        // Principio POO:
        // - ABSTRACCIÓN: el programador solo pasa datos y no se preocupa
        //   por cómo internamente se crea la cuenta.
        public Usuario(int idUsuario, int pin, string nombre, double saldoInicial)
        {
            IdUsuario = idUsuario;  // Asigna el ID al usuario.
            Pin = pin;              // Guarda el PIN.
            Nombre = nombre;        // Asigna el nombre.
            Cuenta = new Cuenta(saldoInicial);  // Crea una nueva cuenta con saldo inicial.
        }

        // MÉTODO: ValidarAcceso(int pinIngresado)
        // Verifica si el PIN ingresado por el usuario coincide con el registrado.
        // Devuelve 'true' si el PIN es correcto, 'false' si no lo es.
        //
        // Principio POO:
        // - ABSTRACCIÓN: el usuario no ve cómo se compara el PIN, solo usa el método.
        // - ENCAPSULAMIENTO: el PIN no se expone directamente.
        public bool ValidarAcceso(int pinIngresado)
        {
            return Pin == pinIngresado;
            // Devuelve un valor booleano (true o false) según si el PIN coincide.
        }

        // MÉTODO: CambiarPin(int nuevoPin)
        // Permite cambiar el PIN del usuario, validando que tenga 4 dígitos.
        // Si cumple la condición, el cambio se realiza; si no, muestra un error.
        //
        // Principio POO:
        // - ENCAPSULAMIENTO: el cambio del PIN solo puede hacerse a través de este método.
        public void CambiarPin(int nuevoPin)
        {
            // Convierte el número a texto para contar los dígitos.
            if (nuevoPin.ToString().Length == 4)
            {
                Pin = nuevoPin;  // Actualiza el PIN si cumple la validación.
                Console.WriteLine("PIN cambiado correctamente.");
            }
            else
            {
                Console.WriteLine("El PIN debe tener 4 dígitos.");
                // Mensaje de error si el PIN no tiene longitud válida.
            }
        }
    }
}
