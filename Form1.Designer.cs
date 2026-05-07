namespace CalculadoraBasica
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblOperacion = new Label();
            txtPantalla = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnLimpiar = new Button();
            btnBorrar = new Button();
            btnDivision = new Button();
            btnMultiplicacion = new Button();
            btnSiete = new Button();
            btnOcho = new Button();
            btnNueve = new Button();
            btnSuma = new Button();
            btnCuatro = new Button();
            btnCinco = new Button();
            btnSeis = new Button();
            btnResta = new Button();
            btnUno = new Button();
            btnDos = new Button();
            btnTres = new Button();
            btnIgual = new Button();
            btnMasMenos = new Button();
            btnCero = new Button();
            btnPunto = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblOperacion
            // 
            lblOperacion.Font = new Font("Arial Rounded MT Bold", 16F);
            lblOperacion.ForeColor = SystemColors.GrayText;
            lblOperacion.Location = new Point(4, 4);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(320, 30);
            lblOperacion.TabIndex = 0;
            lblOperacion.Text = "Listo para calcular =^..^=";
            lblOperacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPantalla
            // 
            txtPantalla.Font = new Font("Segoe UI", 24F);
            txtPantalla.Location = new Point(4, 37);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.Size = new Size(320, 61);
            txtPantalla.TabIndex = 1;
            txtPantalla.Text = "0";
            txtPantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnLimpiar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBorrar, 1, 0);
            tableLayoutPanel1.Controls.Add(btnDivision, 2, 0);
            tableLayoutPanel1.Controls.Add(btnMultiplicacion, 3, 0);
            tableLayoutPanel1.Controls.Add(btnSiete, 0, 1);
            tableLayoutPanel1.Controls.Add(btnOcho, 1, 1);
            tableLayoutPanel1.Controls.Add(btnNueve, 2, 1);
            tableLayoutPanel1.Controls.Add(btnSuma, 3, 1);
            tableLayoutPanel1.Controls.Add(btnCuatro, 0, 2);
            tableLayoutPanel1.Controls.Add(btnCinco, 1, 2);
            tableLayoutPanel1.Controls.Add(btnSeis, 2, 2);
            tableLayoutPanel1.Controls.Add(btnResta, 3, 2);
            tableLayoutPanel1.Controls.Add(btnUno, 0, 3);
            tableLayoutPanel1.Controls.Add(btnDos, 1, 3);
            tableLayoutPanel1.Controls.Add(btnTres, 2, 3);
            tableLayoutPanel1.Controls.Add(btnIgual, 3, 3);
            tableLayoutPanel1.Controls.Add(btnMasMenos, 0, 4);
            tableLayoutPanel1.Controls.Add(btnCero, 1, 4);
            tableLayoutPanel1.Controls.Add(btnPunto, 2, 4);
            tableLayoutPanel1.Font = new Font("Arial Rounded MT Bold", 18F);
            tableLayoutPanel1.Location = new Point(4, 104);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(320, 319);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gainsboro;
            btnLimpiar.Location = new Point(3, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(74, 57);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "C";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.Gainsboro;
            btnBorrar.Location = new Point(83, 3);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(74, 57);
            btnBorrar.TabIndex = 1;
            btnBorrar.Text = "<-";
            btnBorrar.UseVisualStyleBackColor = false;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnDivision
            // 
            btnDivision.BackColor = Color.LightPink;
            btnDivision.Location = new Point(163, 3);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(74, 57);
            btnDivision.TabIndex = 2;
            btnDivision.Tag = "/";
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = false;
            btnDivision.Click += BotonOperador_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.BackColor = Color.LightPink;
            btnMultiplicacion.Location = new Point(243, 3);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(74, 57);
            btnMultiplicacion.TabIndex = 3;
            btnMultiplicacion.Tag = "*";
            btnMultiplicacion.Text = "x";
            btnMultiplicacion.UseVisualStyleBackColor = false;
            btnMultiplicacion.Click += BotonOperador_Click;
            // 
            // btnSiete
            // 
            btnSiete.Location = new Point(3, 66);
            btnSiete.Name = "btnSiete";
            btnSiete.Size = new Size(74, 57);
            btnSiete.TabIndex = 4;
            btnSiete.Text = "7";
            btnSiete.Click += BotonDigito_Click;
            // 
            // btnOcho
            // 
            btnOcho.Location = new Point(83, 66);
            btnOcho.Name = "btnOcho";
            btnOcho.Size = new Size(74, 57);
            btnOcho.TabIndex = 5;
            btnOcho.Text = "8";
            btnOcho.Click += BotonDigito_Click;
            // 
            // btnNueve
            // 
            btnNueve.Location = new Point(163, 66);
            btnNueve.Name = "btnNueve";
            btnNueve.Size = new Size(74, 57);
            btnNueve.TabIndex = 6;
            btnNueve.Text = "9";
            btnNueve.Click += BotonDigito_Click;
            // 
            // btnSuma
            // 
            btnSuma.BackColor = Color.Pink;
            btnSuma.Location = new Point(243, 66);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(74, 57);
            btnSuma.TabIndex = 7;
            btnSuma.Tag = "+";
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = false;
            btnSuma.Click += BotonOperador_Click;
            // 
            // btnCuatro
            // 
            btnCuatro.Location = new Point(3, 129);
            btnCuatro.Name = "btnCuatro";
            btnCuatro.Size = new Size(74, 57);
            btnCuatro.TabIndex = 8;
            btnCuatro.Text = "4";
            btnCuatro.Click += BotonDigito_Click;
            // 
            // btnCinco
            // 
            btnCinco.Location = new Point(83, 129);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(74, 57);
            btnCinco.TabIndex = 9;
            btnCinco.Text = "5";
            btnCinco.Click += BotonDigito_Click;
            // 
            // btnSeis
            // 
            btnSeis.Location = new Point(163, 129);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(74, 57);
            btnSeis.TabIndex = 10;
            btnSeis.Text = "6";
            btnSeis.Click += BotonDigito_Click;
            // 
            // btnResta
            // 
            btnResta.BackColor = Color.Pink;
            btnResta.Location = new Point(243, 129);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(74, 57);
            btnResta.TabIndex = 11;
            btnResta.Tag = "-";
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = false;
            btnResta.Click += BotonOperador_Click;
            // 
            // btnUno
            // 
            btnUno.Location = new Point(3, 192);
            btnUno.Name = "btnUno";
            btnUno.Size = new Size(74, 57);
            btnUno.TabIndex = 12;
            btnUno.Text = "1";
            btnUno.Click += BotonDigito_Click;
            // 
            // btnDos
            // 
            btnDos.Location = new Point(83, 192);
            btnDos.Name = "btnDos";
            btnDos.Size = new Size(74, 57);
            btnDos.TabIndex = 13;
            btnDos.Text = "2";
            btnDos.Click += BotonDigito_Click;
            // 
            // btnTres
            // 
            btnTres.Location = new Point(163, 192);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(74, 57);
            btnTres.TabIndex = 14;
            btnTres.Text = "3";
            btnTres.Click += BotonDigito_Click;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.Pink;
            btnIgual.Location = new Point(243, 192);
            btnIgual.Name = "btnIgual";
            tableLayoutPanel1.SetRowSpan(btnIgual, 2);
            btnIgual.Size = new Size(74, 115);
            btnIgual.TabIndex = 15;
            btnIgual.Tag = "=";
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += BotonOperador_Click;
            // 
            // btnMasMenos
            // 
            btnMasMenos.Location = new Point(3, 255);
            btnMasMenos.Name = "btnMasMenos";
            btnMasMenos.Size = new Size(74, 61);
            btnMasMenos.TabIndex = 16;
            btnMasMenos.Text = "+/-";
            btnMasMenos.Click += btnMasMenos_Click;
            // 
            // btnCero
            // 
            btnCero.Location = new Point(83, 255);
            btnCero.Name = "btnCero";
            btnCero.Size = new Size(74, 61);
            btnCero.TabIndex = 17;
            btnCero.Text = "0";
            btnCero.Click += BotonDigito_Click;
            // 
            // btnPunto
            // 
            btnPunto.Location = new Point(163, 255);
            btnPunto.Name = "btnPunto";
            btnPunto.Size = new Size(74, 61);
            btnPunto.TabIndex = 18;
            btnPunto.Text = ".";
            btnPunto.Click += BotonDigito_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(332, 423);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txtPantalla);
            Controls.Add(lblOperacion);
            Name = "Form1";
            Text = "Calculadora Básica";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOperacion;
        private TextBox txtPantalla;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnLimpiar;
        private Button btnDivision;
        private Button btnBorrar;
        private Button btnMultiplicacion;
        private Button btnSiete;
        private Button btnOcho;
        private Button btnNueve;
        private Button btnCuatro;
        private Button btnCinco;
        private Button btnSeis;
        private Button btnUno;
        private Button btnDos;
        private Button btnTres;
        private Button btnCero;
        private Button btnPunto;
        private Button btnIgual;
        private Button btnResta;
        private Button btnSuma;
        private Button btnMasMenos;
    }
}