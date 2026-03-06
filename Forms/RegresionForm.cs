using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using EVAP2_IA.Algoritmos;
using EVAP2_IA.Utilidades;

namespace EVAP2_IA.Forms
{
    public class RegresionForm : UserControl
    {
        // Controles
        private DataGridView gridDatos;
        private Button btnCargarCSV;
        private Button btnCalcular;
        private Button btnPredecir;
        private Button btnAgregarFila;
        private TextBox txtPredecirX;
        private Label lblResultado;
        private Label lblMSE;
        private Label lblPrediccion;
        private Chart grafico;

        // Algoritmo y datos
        private RegresionLineal modelo = new RegresionLineal();
        private LectorCSV lector = new LectorCSV();
        private bool modeloEntrenado = false;

        public RegresionForm()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Padding = new Padding(15);
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Panel izquierdo 
            Panel panelIzq = new Panel();
            panelIzq.Width = 380;
            panelIzq.Dock = DockStyle.Left;
            panelIzq.Padding = new Padding(0, 0, 10, 0);

            // Título
            Label lblTitulo = CrearLabel("Regresión Lineal Simple", 14, true);
            lblTitulo.Location = new Point(0, 10);
            lblTitulo.Size = new Size(360, 30);

            // Botones de carga
            btnCargarCSV = CrearBoton("📂  Cargar CSV", Color.FromArgb(52, 152, 219));
            btnCargarCSV.Location = new Point(0, 50);
            btnCargarCSV.Size = new Size(175, 38);
            btnCargarCSV.Click += BtnCargarCSV_Click;

            btnAgregarFila = CrearBoton("➕  Agregar Fila", Color.FromArgb(46, 204, 113));
            btnAgregarFila.Location = new Point(185, 50);
            btnAgregarFila.Size = new Size(175, 38);
            btnAgregarFila.Click += (s, e) => gridDatos.Rows.Add();

            // Grid de datos
            Label lblDatos = CrearLabel("Datos (X, Y):", 9, false);
            lblDatos.Location = new Point(0, 100);

            gridDatos = new DataGridView();
            gridDatos.Location = new Point(0, 120);
            gridDatos.Size = new Size(360, 200);
            gridDatos.BackgroundColor = Color.White;
            gridDatos.BorderStyle = BorderStyle.None;
            gridDatos.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            gridDatos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            gridDatos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridDatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            gridDatos.EnableHeadersVisualStyles = false;
            gridDatos.AllowUserToAddRows = false;
            gridDatos.Columns.Add("colX", "X");
            gridDatos.Columns.Add("colY", "Y");
            gridDatos.Columns[0].Width = 175;
            gridDatos.Columns[1].Width = 175;

            // Botón calcular
            btnCalcular = CrearBoton("⚙️  Calcular Regresión", Color.FromArgb(52, 73, 94));
            btnCalcular.Location = new Point(0, 335);
            btnCalcular.Size = new Size(360, 42);
            btnCalcular.Click += BtnCalcular_Click;

            // Panel de resultados
            Panel panelResultados = new Panel();
            panelResultados.Location = new Point(0, 390);
            panelResultados.Size = new Size(360, 110);
            panelResultados.BackColor = Color.White;
            panelResultados.Paint += (s, e) => {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(52, 152, 219), 2),
                    0, 0, panelResultados.Width - 1, panelResultados.Height - 1);
            };

            Label lblResultadoTitulo = CrearLabel("📊  Resultados:", 9, true);
            lblResultadoTitulo.Location = new Point(10, 8);
            lblResultadoTitulo.Size = new Size(340, 20);

            lblResultado = CrearLabel("Ecuación: —", 9, false);
            lblResultado.Location = new Point(10, 30);
            lblResultado.Size = new Size(340, 20);
            lblResultado.ForeColor = Color.FromArgb(52, 152, 219);

            lblMSE = CrearLabel("MSE: —", 9, false);
            lblMSE.Location = new Point(10, 55);
            lblMSE.Size = new Size(340, 20);

            panelResultados.Controls.AddRange(new Control[] { lblResultadoTitulo, lblResultado, lblMSE });

            // Panel predicción
            Label lblPredTitulo = CrearLabel("🔮  Hacer Predicción:", 9, true);
            lblPredTitulo.Location = new Point(0, 515);
            lblPredTitulo.Size = new Size(200, 20);

            txtPredecirX = new TextBox();
            txtPredecirX.Location = new Point(0, 540);
            txtPredecirX.Size = new Size(200, 30);
            txtPredecirX.Font = new Font("Segoe UI", 10f);
            txtPredecirX.PlaceholderText = "Ingresa valor de X...";

            btnPredecir = CrearBoton("Predecir Y →", Color.FromArgb(155, 89, 182));
            btnPredecir.Location = new Point(210, 538);
            btnPredecir.Size = new Size(150, 34);
            btnPredecir.Click += BtnPredecir_Click;

            lblPrediccion = CrearLabel("", 10, true);
            lblPrediccion.Location = new Point(0, 580);
            lblPrediccion.Size = new Size(360, 25);
            lblPrediccion.ForeColor = Color.FromArgb(155, 89, 182);

            panelIzq.Controls.AddRange(new Control[] {
                lblTitulo, btnCargarCSV, btnAgregarFila,
                lblDatos, gridDatos, btnCalcular,
                panelResultados, lblPredTitulo,
                txtPredecirX, btnPredecir, lblPrediccion
            });

            // Panel derecho — Gráfico 
            Panel panelDer = new Panel();
            panelDer.Dock = DockStyle.Fill;
            panelDer.Padding = new Padding(10, 0, 0, 0);

            Label lblGrafico = CrearLabel("Gráfico de Regresión", 11, true);
            lblGrafico.Location = new Point(10, 10);
            lblGrafico.Size = new Size(400, 25);

            grafico = new Chart();
            grafico.Location = new Point(10, 40);
            grafico.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grafico.Size = new Size(panelDer.Width - 20, panelDer.Height - 60);
            grafico.BackColor = Color.White;

            ChartArea area = new ChartArea("Area1");
            area.BackColor = Color.White;
            area.AxisX.Title = "X";
            area.AxisY.Title = "Y";
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            grafico.ChartAreas.Add(area);

            panelDer.Controls.AddRange(new Control[] { lblGrafico, grafico });

            this.Controls.Add(panelDer);
            this.Controls.Add(panelIzq);
        }

        // Eventos 

        private void BtnCargarCSV_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Archivos CSV|*.csv";
            dialogo.Title = "Seleccionar archivo CSV para Regresión";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    lector.CargarParaRegresion(dialogo.FileName);
                    gridDatos.Rows.Clear();

                    double[] x = lector.ObtenerColumnasX();
                    double[] y = lector.ColumnasY;

                    for (int i = 0; i < x.Length; i++)
                        gridDatos.Rows.Add(x[i].ToString(), y[i].ToString());

                    MessageBox.Show($"✅ CSV cargado correctamente.\n{x.Length} filas encontradas.",
                        "Carga exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Error al cargar CSV:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Leer datos del grid
                int n = gridDatos.Rows.Count;
                if (n < 2)
                {
                    MessageBox.Show("Necesitas al menos 2 filas de datos.", "Datos insuficientes",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double[] x = new double[n];
                double[] y = new double[n];

                for (int i = 0; i < n; i++)
                {
                    if (!double.TryParse(gridDatos.Rows[i].Cells[0].Value?.ToString(), out x[i]) ||
                        !double.TryParse(gridDatos.Rows[i].Cells[1].Value?.ToString(), out y[i]))
                    {
                        MessageBox.Show($"Valor inválido en la fila {i + 1}. Verifica los datos.",
                            "Error en datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Entrenar modelo
                modelo.Entrenar(x, y);
                modeloEntrenado = true;

                // Mostrar resultados
                string signo = modelo.Intercepto >= 0 ? "+" : "-";
                lblResultado.Text = $"Ecuación: ŷ = {modelo.Pendiente:F4}x {signo} {Math.Abs(modelo.Intercepto):F4}";
                lblMSE.Text = $"MSE: {modelo.MSE:F6}";

                // Dibujar gráfico
                DibujarGrafico(x, y);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al calcular:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPredecir_Click(object sender, EventArgs e)
        {
            if (!modeloEntrenado)
            {
                MessageBox.Show("Primero debes calcular la regresión.", "Modelo no entrenado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPredecirX.Text, out double xValor))
            {
                MessageBox.Show("Ingresa un valor numérico válido para X.", "Valor inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double prediccion = modelo.Predecir(xValor);
            lblPrediccion.Text = $"Para X = {xValor}  →  Ŷ = {prediccion:F4}";
        }

        private void DibujarGrafico(double[] x, double[] y)
        {
            grafico.Series.Clear();

            // Serie de puntos reales
            Series puntos = new Series("Datos reales");
            puntos.ChartType = SeriesChartType.Point;
            puntos.MarkerStyle = MarkerStyle.Circle;
            puntos.MarkerSize = 8;
            puntos.Color = Color.FromArgb(52, 152, 219);

            for (int i = 0; i < x.Length; i++)
                puntos.Points.AddXY(x[i], y[i]);

            // Línea de tendencia
            Series linea = new Series("Línea de tendencia");
            linea.ChartType = SeriesChartType.Line;
            linea.Color = Color.FromArgb(231, 76, 60);
            linea.BorderWidth = 2;

            double minX = x[0], maxX = x[0];
            for (int i = 1; i < x.Length; i++)
            {
                if (x[i] < minX) minX = x[i];
                if (x[i] > maxX) maxX = x[i];
            }

            linea.Points.AddXY(minX, modelo.Predecir(minX));
            linea.Points.AddXY(maxX, modelo.Predecir(maxX));

            grafico.Series.Add(puntos);
            grafico.Series.Add(linea);
        }

        // Helpers 

        private Label CrearLabel(string texto, float size, bool bold)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
        }

        private Button CrearBoton(string texto, Color color)
        {
            return new Button
            {
                Text = texto,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                FlatAppearance = { BorderSize = 0 }
            };
        }
    }
}