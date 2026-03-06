# EVAP2_IA — Proyecto Final de Intriducción a la Inteligencia Artificial

Aplicación de escritorio en C# (.NET 8) con Windows Forms que implementa 
algoritmos de Machine Learning desde cero, sin librerías externas de ML.

## Algoritmos Implementados

### Regresión Lineal Simple
- Método de Mínimos Cuadrados para calcular pendiente e intercepto
- Cálculo de Error Cuadrático Medio (MSE)
- Predicción de valores Y dado un X
- Visualización con scatter plot y línea de tendencia

### K-Nearest Neighbors (KNN)
- Distancia Euclidiana calculada manualmente
- Raíz cuadrada implementada con método Newton-Raphson
- Ordenamiento con Bubble Sort manual
- Clasificación por votación de mayoría
- Visualización de puntos coloreados por clase

## Tecnologías
- Lenguaje: C#
- Framework: .NET 8
- Interfaz: Windows Forms
- Gráficos: WinForms.DataVisualization

## Restricciones Técnicas
Toda la matemática está implementada manualmente:
- Sin uso de Scikit-learn, ML.NET ni similares
- Sin Math.Sqrt (reemplazado con Newton-Raphson)
- Sin Array.Sort (reemplazado con Bubble Sort)

## Cómo usar
1. Clonar el repositorio
2. Abrir `EVAP2_IA.sln` en Visual Studio 2022
3. Compilar con Ctrl+Shift+B
4. Ejecutar con F5

## Formato de archivos CSV

**Regresión Lineal:**
```csv
X,Y
1,2.5
2,4.1
```

**KNN:**
```csv
X1,X2,Clase
1.4,0.2,Setosa
4.7,1.4,Versicolor
```

## Autor
Proyecto Final — Materia: Inteligencia Artificial
```

---

### Paso 2 — Hacer commit de todo

En Visual Studio ve a **Git → Cambios de Git** (o `Ctrl+0, Ctrl+G`):

1. Verás todos los archivos modificados en la lista
2. En el campo **Mensaje** escribe:
```
Proyecto Final IA completo - Regresion Lineal y KNN implementados desde cero
```
3. Clic en **Confirmar todo** (Commit All)

---

### Paso 3 — Subir a GitHub (Push)

1. Después del commit verás el botón **"Insertar"** o **"Push"** con una flecha hacia arriba ↑
2. Clic en ese botón
3. Visual Studio te pedirá crear el repositorio en GitHub si no existe aún:
   - Nombre: `EVAP2_IA`
   - Visibilidad: **Público** ✅
4. Clic en **Publicar**

---

### Paso 4 — Verificar en GitHub

1. Ve a `github.com/TuUsuario/EVAP2_IA`
2. Verifica que aparezcan todas las carpetas:
```
📁 Algoritmos/
   ├── RegresionLineal.cs
   └── KNN.cs
📁 Utilidades/
   └── LectorCSV.cs
📁 Forms/
   ├── RegresionForm.cs
   └── KNNForm.cs
📄 MainForm.cs
📄 README.md