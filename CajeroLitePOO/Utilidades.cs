using System;

namespace CajeroLitePOO
{

    // CLASE ESTÁTICA: Utilidades
    // Principio de POO aplicado: ENCAPSULAMIENTO
    // Esta clase agrupa funciones de apoyo (métodos reutilizables)
    // que pueden ser utilizadas en diferentes partes del programa,
    // sin necesidad de duplicar código.
    public static class Utilidades
    {
    
        // MÉTODO: ValidarMonto
        // Principio de POO aplicado: ABSTRACCIÓN
        // Este método representa una tarea específica y oculta los
        // detalles de validación del monto, de modo que las demás
        // clases solo necesitan llamarlo sin preocuparse por la lógica interna.
        //
        // Descripción:
        // - Muestra un mensaje en pantalla (parámetro 'mensaje')
        // - Solicita al usuario un valor numérico
        // - Valida que sea un número mayor que cero
        // - Repite el proceso si el dato es inválido
        public static double ValidarMonto(string mensaje)
        {
            double monto; // Variable local para almacenar el monto válido

            do
            {
                // Solicita el monto al usuario
                Console.Write(mensaje);
            }
            // Se repite mientras:
            // - La conversión de texto a número falle (TryParse == false)
            // - O el monto ingresado sea menor o igual a cero
            while (!double.TryParse(Console.ReadLine(), out monto) || monto <= 0);

            // Retorna el valor validado al método que lo invocó
            return monto;
        }
    }
}
