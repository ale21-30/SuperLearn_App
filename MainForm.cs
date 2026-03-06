using System;
using System.Windows.Forms;

namespace EVAP2_IA
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            // Configuración general de la ventana
            this.Text = "Proyecto Final IA — EVAP2";
            this.Size = new System.Drawing.Size(950, 700);
            this.MinimumSize = new System.Drawing.Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);

            // TabControl principal
            TabControl tabControl = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new System.Drawing.Font("Segoe UI", 10f);

            // Pestaña 1 — Regresión Lineal
            TabPage tabRegresion = new TabPage("📈  Regresión Lineal");
            tabRegresion.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            tabRegresion.Controls.Add(new Forms.RegresionForm() { Dock = DockStyle.Fill });

            // Pestaña 2 — KNN
            TabPage tabKNN = new TabPage("🗺️  K-Nearest Neighbors");
            tabKNN.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            tabKNN.Controls.Add(new Forms.KNNForm() { Dock = DockStyle.Fill });

            tabControl.TabPages.Add(tabRegresion);
            tabControl.TabPages.Add(tabKNN);

            this.Controls.Add(tabControl);
        }
    }
}