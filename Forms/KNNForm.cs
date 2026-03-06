using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using EVAP2_IA.Algoritmos;
using EVAP2_IA.Utilidades;

namespace EVAP2_IA.Forms
{
    public class KNNForm : UserControl
    {
        private DataGridView gridDatos;
        private Button btnCargarCSV;
        private Button btnClasificar;
        private Button btnAgregarFila;
        private NumericUpDown nudK;
        private TextBox txtX1;
        private TextBox txtX2;
        private Label lblResultado;
        private Chart grafico;

        private KNN modelo = new KNN();
        private LectorCSV lector = new LectorCSV();

        public KNNForm()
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

            Label lblTitulo = CrearLabel("K-Nearest Neighbors (KNN)", 14, true);
            lblTitulo.Location = new Point(0, 10);
            lblTitulo.Size = new Size(360, 30);

            // Botones carga
            btnCargarCSV = CrearBoton("📂  Cargar CSV", Color.FromArgb(52, 152, 219));
            btnCargarCSV.Location = new Point(0, 50);
            btnCargarCSV.Size = new Size(175, 38);
            btnCargarCSV.Click += BtnCargarCSV_Click;

            btnAgregarFila = CrearBoton("➕  Agregar Fila", Color.FromArgb(46, 204, 113));
            btnAgregarFila.Location = new Point(185, 50);
            btnAgregarFila.Size = new Size(175, 38);
            btnAgregarFila.Click += (s, e) => gridDatos.Rows.Add();

            // Grid
            Label lblDatos = CrearLabel("Datos (X1, X2, Clase):", 9, false);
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
            gridDatos.Columns.Add("colX1", "X1");
            gridDatos.Columns.Add("colX2", "X2");
            gridDatos.Columns.Add("colClase", "Clase");
            gridDatos.Columns[0].Width = 110;
            gridDatos.Columns[1].Width = 110;
            gridDatos.Columns[2].Width = 130;

            // Valor de K
            Label lblK = CrearLabel("Valor de K (vecinos):", 9, true);
            lblK.Location = new Point(0, 335);

            nudK = new NumericUpDown();
            nudK.Location = new Point(0, 358);
            nudK.Size = new Size(100, 30);
            nudK.Minimum = 1;
            nudK.Maximum = 20;
            nudK.Value = 3;
            nudK.Font = new Font("Segoe UI", 10f);

            // Nuevo punto
            Label lblNuevoPunto = CrearLabel("🔮  Nuevo punto a clasificar:", 9, true);
            lblNuevoPunto.Location = new Point(0, 400);

            Label lblX1 = CrearLabel("X1:", 9, false);
            lblX1.Location = new Point(0, 425);

            txtX1 = new TextBox();
            txtX1.Location = new Point(30, 422);
            txtX1.Size = new Size(140, 28);
            txtX1.Font = new Font("Segoe UI", 10f);
            txtX1.PlaceholderText = "Valor X1...";

            Label lblX2 = CrearLabel("X2:", 9, false);
            lblX2.Location = new Point(185, 425);

            txtX2 = new TextBox();
            txtX2.Location = new Point(215, 422);
            txtX2.Size = new Size(140, 28);
            txtX2.Font = new Font("Segoe UI", 10f);
            txtX2.PlaceholderText = "Valor X2...";

            btnClasificar = CrearBoton("⚙️  Clasificar Punto", Color.FromArgb(52, 73, 94));
            btnClasificar.Location = new Point(0, 465);
            btnClasificar.Size = new Size(360, 42);
            btnClasificar.Click += BtnClasificar_Click;

            // Resultado
            Panel panelResultado = new Panel();
            panelResultado.Location = new Point(0, 520);
            panelResultado.Size = new Size(360, 60);
            panelResultado.BackColor = Color.White;
            panelResultado.Paint += (s, e) => {
                e.Graphics.DrawRectangle(new Pen(Color.FromArgb(46, 204, 113), 2),
                    0, 0, panelResultado.Width - 1, panelResultado.Height - 1);
            };

            lblResultado = CrearLabel("Clase asignada: —", 11, true);
            lblResultado.Location = new Point(10, 18);
            lblResultado.Size = new Size(340, 25);
            lblResultado.ForeColor = Color.FromArgb(39, 174, 96);
            panelResultado.Controls.Add(lblResultado);

            panelIzq.Controls.AddRange(new Control[] {
                lblTitulo, btnCargarCSV, btnAgregarFila,
                lblDatos, gridDatos, lblK, nudK,
                lblNuevoPunto, lblX1, txtX1, lblX2, txtX2,
                btnClasificar, panelResultado
            });

            // Panel derecho — Gráfico 
            Panel panelDer = new Panel();
            panelDer.Dock = DockStyle.Fill;
            panelDer.Padding = new Padding(10, 0, 0, 0);

            Label lblGrafico = CrearLabel("Mapa de Puntos por Clase", 11, true);
            lblGrafico.Location = new Point(10, 10);
            lblGrafico.Size = new Size(400, 25);

            grafico = new Chart();
            grafico.Location = new Point(10, 40);
            grafico.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grafico.Size = new Size(panelDer.Width - 20, panelDer.Height - 60);
            grafico.BackColor = Color.White;

            ChartArea area = new ChartArea("Area1");
            area.BackColor = Color.White;
            area.AxisX.Title = "X1";
            area.AxisY.Title = "X2";
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            grafico.ChartAreas.Add(area);

            Legend leyenda = new Legend();
            grafico.Legends.Add(leyenda);

            panelDer.Controls.AddRange(new Control[] { lblGrafico, grafico });

            this.Controls.Add(panelDer);
            this.Controls.Add(panelIzq);
        }

        // Eventos

        private void BtnCargarCSV_Click(object sender, EventArgs e)
        {
            using OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Archivos CSV|*.csv";
            dialogo.Title = "Seleccionar archivo CSV para KNN";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    lector.CargarParaKNN(dialogo.FileName);
                    gridDatos.Rows.Clear();

                    for (int i = 0; i < lector.Datos.Length; i++)
                    {
                        string x1 = lector.Datos[i].Length > 0 ? lector.Datos[i][0].ToString() : "";
                        string x2 = lector.Datos[i].Length > 1 ? lector.Datos[i][1].ToString() : "";
                        gridDatos.Rows.Add(x1, x2, lector.Etiquetas[i]);
                    }

                    DibujarGrafico();

                    MessageBox.Show($"✅ CSV cargado correctamente.\n{lector.Datos.Length} filas encontradas.",
                        "Carga exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Error al cargar CSV:\n{ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClasificar_Click(object sender, EventArgs e)
        {
            try
            {
                int n = gridDatos.Rows.Count;
                if (n < 1)
                {
                    MessageBox.Show("Carga datos antes de clasificar.", "Sin datos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtX1.Text, out double x1) ||
                    !double.TryParse(txtX2.Text, out double x2))
                {
                    MessageBox.Show("Ingresa valores numéricos válidos para X1 y X2.", "Valor inválido",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Construir datos desde el grid
                double[][] datos = new double[n][];
                string[] etiquetas = new string[n];

                for (int i = 0; i < n; i++)
                {
                    double.TryParse(gridDatos.Rows[i].Cells[0].Value?.ToString(), out double gx1);
                    double.TryParse(gridDatos.Rows[i].Cells[1].Value?.ToString(), out double gx2);
                    datos[i] = new double[] { gx1, gx2 };
                    etiquetas[i] = gridDatos.Rows[i].Cells[2].Value?.ToString() ?? "";
                }

                int k = (int)nudK.Value;
                string claseAsignada = modelo.Clasificar(datos, etiquetas, new double[] { x1, x2 }, k);

                lblResultado.Text = $"Clase asignada: {claseAsignada}";
                DibujarGrafico(x1, x2, claseAsignada);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Error al clasificar:\n{ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DibujarGrafico(double? nuevoPuntoX1 = null, double? nuevoPuntoX2 = null, string claseNuevo = null)
        {
            grafico.Series.Clear();

            // Colores para clases
            Color[] colores = {
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(231, 76, 60),
                Color.FromArgb(46, 204, 113),
                Color.FromArgb(155, 89, 182),
                Color.FromArgb(230, 126, 34)
            };

            // Agrupar por clase
            var clases = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<(double, double)>>();

            for (int i = 0; i < gridDatos.Rows.Count; i++)
            {
                double.TryParse(gridDatos.Rows[i].Cells[0].Value?.ToString(), out double gx1);
                double.TryParse(gridDatos.Rows[i].Cells[1].Value?.ToString(), out double gx2);
                string clase = gridDatos.Rows[i].Cells[2].Value?.ToString() ?? "?";

                if (!clases.ContainsKey(clase))
                    clases[clase] = new System.Collections.Generic.List<(double, double)>();
                clases[clase].Add((gx1, gx2));
            }

            int colorIdx = 0;
            foreach (var par in clases)
            {
                Series serie = new Series(par.Key);
                serie.ChartType = SeriesChartType.Point;
                serie.MarkerStyle = MarkerStyle.Circle;
                serie.MarkerSize = 10;
                serie.Color = colores[colorIdx % colores.Length];

                foreach (var punto in par.Value)
                    serie.Points.AddXY(punto.Item1, punto.Item2);

                grafico.Series.Add(serie);
                colorIdx++;
            }

            // Mostrar nuevo punto clasificado
            if (nuevoPuntoX1.HasValue && nuevoPuntoX2.HasValue)
            {
                Series seriNuevo = new Series($"Nuevo → {claseNuevo}");
                seriNuevo.ChartType = SeriesChartType.Point;
                seriNuevo.MarkerStyle = MarkerStyle.Star5;
                seriNuevo.MarkerSize = 15;
                seriNuevo.Color = Color.FromArgb(241, 196, 15);
                seriNuevo.Points.AddXY(nuevoPuntoX1.Value, nuevoPuntoX2.Value);
                grafico.Series.Add(seriNuevo);
            }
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