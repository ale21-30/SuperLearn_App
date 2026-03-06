namespace EVAP2_IA.Algoritmos
{
    public class RegresionLineal
    {
        public double Pendiente { get; private set; }
        public double Intercepto { get; private set; }
        public double MSE { get; private set; }

        // Entrena el modelo calculando pendiente e intercepto
        public void Entrenar(double[] x, double[] y)
        {
            int n = x.Length;

            // Calcular medias
            double mediaX = CalcularMedia(x);
            double mediaY = CalcularMedia(y);

            // Mínimos Cuadrados
            // b1 = Σ(xi - x̄)(yi - ȳ) / Σ(xi - x̄)²
            double numerador = 0;
            double denominador = 0;

            for (int i = 0; i < n; i++)
            {
                numerador += (x[i] - mediaX) * (y[i] - mediaY);
                denominador += (x[i] - mediaX) * (x[i] - mediaX);
            }

            Pendiente = numerador / denominador;

            // b0 = ȳ - b1 * x̄
            Intercepto = mediaY - Pendiente * mediaX;

            // Calcular MSE
            MSE = CalcularMSE(x, y);
        }

        // ŷ = b0 + b1 * x
        public double Predecir(double x)
        {
            return Intercepto + Pendiente * x;
        }

        // MSE = (1/n) * Σ(yi - ŷi)²
        private double CalcularMSE(double[] x, double[] y)
        {
            int n = x.Length;
            double sumaErrores = 0;

            for (int i = 0; i < n; i++)
            {
                double error = y[i] - Predecir(x[i]);
                sumaErrores += error * error;
            }

            return sumaErrores / n;
        }

        // Media aritmética: x̄ = (1/n) * Σxi
        private double CalcularMedia(double[] valores)
        {
            double suma = 0;
            for (int i = 0; i < valores.Length; i++)
                suma += valores[i];
            return suma / valores.Length;
        }
    }
}