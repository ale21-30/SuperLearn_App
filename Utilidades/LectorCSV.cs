using System;
using System.Collections.Generic;
using System.IO;

namespace EVAP2_IA.Utilidades
{
    public class LectorCSV
    {
        // Encabezados de las columnas del CSV
        public string[] Encabezados { get; private set; } = Array.Empty<string>();

        // Datos numéricos (todas las columnas excepto la etiqueta)
        public double[][] Datos { get; private set; } = Array.Empty<double[]>();

        // Etiquetas de clase (última columna, usada para KNN)
        public string[] Etiquetas { get; private set; } = Array.Empty<string>();

        // Columna Y numérica (usada para Regresión Lineal)
        public double[] ColumnasY { get; private set; } = Array.Empty<double>();



        // Carga un CSV para REGRESIÓN LINEAL

        public void CargarParaRegresion(string rutaArchivo)
        {
            List<string> lineas = LeerLineas(rutaArchivo);

            Encabezados = lineas[0].Split(',');

            int n = lineas.Count - 1;
            double[] x = new double[n];
            double[] y = new double[n];

            for (int i = 0; i < n; i++)
            {
                string[] partes = lineas[i + 1].Split(',');

                if (partes.Length < 2)
                    throw new Exception($"Fila {i + 1} tiene menos de 2 columnas.");

                if (!double.TryParse(partes[0].Trim(), out x[i]))
                    throw new Exception($"Valor inválido en fila {i + 1}, columna X: '{partes[0]}'");

                if (!double.TryParse(partes[1].Trim(), out y[i]))
                    throw new Exception($"Valor inválido en fila {i + 1}, columna Y: '{partes[1]}'");
            }

            Datos = new double[n][];
            for (int i = 0; i < n; i++)
                Datos[i] = new double[] { x[i] };

            ColumnasY = y;
        }


        // Carga un CSV para KNN
        // Última columna = etiqueta de clase (texto)
        // Resto de columnas = valores numéricos

        public void CargarParaKNN(string rutaArchivo)
        {
            List<string> lineas = LeerLineas(rutaArchivo);

            Encabezados = lineas[0].Split(',');

            int n = lineas.Count - 1;
            int numColumnas = Encabezados.Length;
            int numFeatures = numColumnas - 1;

            Datos = new double[n][];
            Etiquetas = new string[n];

            for (int i = 0; i < n; i++)
            {
                string[] partes = lineas[i + 1].Split(',');

                if (partes.Length < numColumnas)
                    throw new Exception($"Fila {i + 1} tiene columnas insuficientes.");

                Datos[i] = new double[numFeatures];

                for (int j = 0; j < numFeatures; j++)
                {
                    if (!double.TryParse(partes[j].Trim(), out Datos[i][j]))
                        throw new Exception($"Valor inválido en fila {i + 1}, columna {j + 1}: '{partes[j]}'");
                }

                Etiquetas[i] = partes[numColumnas - 1].Trim();
            }
        }


        // Lee todas las líneas del archivo ignorando

        private List<string> LeerLineas(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
                throw new Exception($"No se encontró el archivo: {rutaArchivo}");

            List<string> lineas = new List<string>();

            using (StreamReader lector = new StreamReader(rutaArchivo))
            {
                string? linea;
                while ((linea = lector.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                        lineas.Add(linea);
                }
            }

            if (lineas.Count < 2)
                throw new Exception("El CSV debe tener al menos una fila de encabezado y una de datos.");

            return lineas;
        }


        // Extrae solo la columna X como arreglo simple
   
        public double[] ObtenerColumnasX()
        {
            double[] x = new double[Datos.Length];
            for (int i = 0; i < Datos.Length; i++)
                x[i] = Datos[i][0];
            return x;
        }
    }
}