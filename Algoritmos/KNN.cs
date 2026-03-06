namespace EVAP2_IA.Algoritmos
{
    public class KNN
    {
        // Clasifica un nuevo punto usando K vecinos más cercanos
        public string Clasificar(double[][] datosEntrenamiento, string[] etiquetas, double[] nuevoPunto, int k)
        {
            int n = datosEntrenamiento.Length;

            // Calcular distancia euclidiana de cada punto al nuevo
            double[] distancias = new double[n];
            for (int i = 0; i < n; i++)
                distancias[i] = DistanciaEuclidiana(datosEntrenamiento[i], nuevoPunto);

            // Obtener índices de los K vecinos más cercanos
            int[] indicesOrdenados = OrdenarIndices(distancias);

            // Votación por mayoría entre los K vecinos
            return VotacionMayoria(etiquetas, indicesOrdenados, k);
        }

        // d = √( Σ(pi - qi)² )
        private double DistanciaEuclidiana(double[] p1, double[] p2)
        {
            double suma = 0;
            for (int i = 0; i < p1.Length; i++)
            {
                double diff = p1[i] - p2[i];
                suma += diff * diff;
            }
            return RaizCuadrada(suma);
        }

        // Raíz cuadrada manual usando método de Newton-Raphson
        private double RaizCuadrada(double numero)
        {
            if (numero == 0) return 0;
            double estimado = numero / 2.0;
            for (int i = 0; i < 1000; i++)
                estimado = (estimado + numero / estimado) / 2.0;
            return estimado;
        }

        // Ordenar índices por distancia ascendente (Bubble Sort)
        private int[] OrdenarIndices(double[] distancias)
        {
            int n = distancias.Length;
            int[] indices = new int[n];
            double[] copia = new double[n];

            for (int i = 0; i < n; i++)
            {
                indices[i] = i;
                copia[i] = distancias[i];
            }

            // Bubble Sort por distancia
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (copia[j] > copia[j + 1])
                    {
                        // Intercambiar distancias
                        double tempDist = copia[j];
                        copia[j] = copia[j + 1];
                        copia[j + 1] = tempDist;

                        // Intercambiar índices
                        int tempIdx = indices[j];
                        indices[j] = indices[j + 1];
                        indices[j + 1] = tempIdx;
                    }
                }
            }

            return indices;
        }

        // Votación por mayoría entre los K vecinos
        private string VotacionMayoria(string[] etiquetas, int[] indicesOrdenados, int k)
        {
            Dictionary<string, int> votos = new Dictionary<string, int>();

            for (int i = 0; i < k; i++)
            {
                string clase = etiquetas[indicesOrdenados[i]];
                if (votos.ContainsKey(clase))
                    votos[clase]++;
                else
                    votos[clase] = 1;
            }

            // Encontrar la clase con más votos
            string ganador = "";
            int maxVotos = -1;

            foreach (var par in votos)
            {
                if (par.Value > maxVotos)
                {
                    maxVotos = par.Value;
                    ganador = par.Key;
                }
            }

            return ganador;
        }
    }
}