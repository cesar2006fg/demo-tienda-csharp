using System;

namespace TiendaEscolar
{
    // Código limpio: Sin duplicidad y fácil de mantener
    public class CalculadoraImpuestos
    {
        // Constante única: si la ley cambia el IVA, solo se edita esta línea
        private const double TasaIva = 0.18;

        private double CalcularIva(double precio)
        {
            return precio * TasaIva;
        }

        public double CalcularTotalLibro(double precio)
        {
            return precio + CalcularIva(precio);
        }

        public double CalcularTotalCuaderno(double precio)
        {
            return precio + CalcularIva(precio);
        }
    }
}
