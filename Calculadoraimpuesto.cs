using System;

namespace TiendaEscolar
{
    // Código con Code Smells: lógica duplicada y "números mágicos" (0.16)
    public class CalculadoraImpuestos
    {
        public double CalcularTotalLibro(double precio)
        {
            // Deuda técnica: El IVA del 16% está escrito directo en cada método
            double impuesto = precio * 0.16;
            return precio + impuesto;
        }

        public double CalcularTotalCuaderno(double precio)
        {
            double impuesto = precio * 0.16;
            return precio + impuesto;
        }
    }
}
