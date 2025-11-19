using System;
// Importa el espacio de nombres 'System', necesario para usar la consola (Console.WriteLine, etc.)
// y las funcionalidades básicas de C#.

namespace CajeroLitePOO
// Define el espacio de nombres principal del proyecto.
// Todas las clases del cajero (Usuario, Cuenta, Cajero, etc.) están agrupadas dentro de este namespace.
{

    // CLASE PRINCIPAL: Program
    // Desde aquí comienza la ejecución del sistema del cajero automático.
    class Program
    {

        // MÉTODO PRINCIPAL: Main(string[] args)
        // Es el método que ejecuta el programa cuando el usuario lo inicia.
        // Aquí se crean los objetos y se llama al método de inicio de sesión.
        //
        // Principios de POO presentes:
        // - INSTANCIACIÓN: se crean objetos de las clases 'Usuario' y 'Cajero'.
        // - ABSTRACCIÓN: se utilizan los métodos de alto nivel sin preocuparse
        //   por su lógica interna (por ejemplo, IniciarSesion()).
        static void Main(string[] args)
        {
            // CREACIÓN DEL OBJETO 'Usuario'
            // Se crea un nuevo usuario del cajero con sus datos iniciales:
            // - ID: 1
            // - PIN: 1234
            // - Nombre: "Harold López"
            // - Saldo inicial: 500,000
            //
            // Aquí se aplica el principio de **ABSTRACCIÓN** y **COMPOSICIÓN**,
            // ya que el usuario tiene internamente una cuenta asociada.
            Usuario usuario = new Usuario(1, 1234, "Harold López", 500000);

            // CREACIÓN DEL OBJETO 'Cajero'
            // Se instancia la clase Cajero, que gestionará las operaciones
            // del sistema (consultar saldo, retirar, depositar, etc.).
            //
            // Principio aplicado:
            // - **INSTANCIACIÓN DE OBJETOS**: se crea una instancia de la clase Cajero.
            Cajero cajero = new Cajero();
            // LLAMADO AL MÉTODO 'IniciarSesion'
            // Se pasa el usuario creado como parámetro para iniciar el proceso.
            // Este método mostrará el menú del cajero y permitirá realizar operaciones.
            //
            // Principio POO aplicado:
            // - **ABSTRACCIÓN**: el método se encarga internamente del flujo del sistema,
            //   sin que desde 'Program' tengamos que saber cómo funciona el menú.
            cajero.IniciarSesion(usuario);
        }
    }
}
