using System.Globalization;

namespace CalculadoraBasica
{
    public partial class Form1 : Form
    {
        private bool iniciarNuevaEntrada = true;
        private string? operacionPendiente = null;
        private decimal acumulador = 0;
        private string historial = "";

        private readonly string separadorDecimal =
            CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

        public Form1()
        {
            InitializeComponent();

            txtPantalla.Text = "0";
            lblOperacion.Text = "Lista para calcular";
        }

        // =========================
        // BOTONES NUMÉRICOS
        // =========================

        public void BotonDigito_Click(object sender, EventArgs e)
        {
            if (sender is Button boton)
            {
                AgregarAPantalla(boton.Text);
            }
        }

        private void AgregarAPantalla(string valor)
        {
            if (valor == separadorDecimal &&
                txtPantalla.Text.Contains(separadorDecimal))
            {
                return;
            }

            if (iniciarNuevaEntrada)
            {
                txtPantalla.Text =
                    valor == separadorDecimal
                    ? "0" + separadorDecimal
                    : valor;

                iniciarNuevaEntrada = false;
            }
            else
            {
                if (txtPantalla.Text == "0" &&
                    valor != separadorDecimal)
                {
                    txtPantalla.Text = valor;
                }
                else
                {
                    txtPantalla.Text += valor;
                }
            }

            if (operacionPendiente != null)
            {
                lblOperacion.Text = historial + txtPantalla.Text;
            }
        }

        // =========================
        // OPERADORES
        // =========================

        private void BotonOperador_Click(object sender, EventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag is not string nuevoOperador)
            {
                return;
            }

            if (!ObtenerValorPantalla(out decimal numeroActual))
            {
                return;
            }

            if (operacionPendiente == null)
            {
                acumulador = numeroActual;
            }
            else
            {
                if (!AplicarOperacionPendiente(numeroActual, out decimal resultado))
                {
                    return;
                }

                acumulador = resultado;
            }

            txtPantalla.Text = FormatearNumero(acumulador);

            operacionPendiente = nuevoOperador;
            iniciarNuevaEntrada = true;

            // Guardar historial parcial (ej: "7 + ")
            historial = $"{FormatearNumero(acumulador)} {nuevoOperador} ";
            lblOperacion.Text = historial;
        }

        // =========================
        // IGUAL
        // =========================

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (operacionPendiente == null)
            {
                return;
            }

            if (!ObtenerValorPantalla(out decimal numeroActual))
            {
                return;
            }

            if (!AplicarOperacionPendiente(numeroActual, out decimal resultado))
            {
                return;
            }

            // Mostrar operación completa arriba (ej: "7 + 9 = 16")
            string operacionCompleta =
                $"{historial}{FormatearNumero(numeroActual)}";

            txtPantalla.Text = FormatearNumero(resultado);

            lblOperacion.Text =
                $"{operacionCompleta} = {FormatearNumero(resultado)}";

            acumulador = resultado;
            operacionPendiente = null;
            historial = "";
            iniciarNuevaEntrada = true;
        }

        // =========================
        // OPERACIONES
        // =========================

        private bool AplicarOperacionPendiente(
            decimal numeroActual,
            out decimal resultado)
        {
            resultado = acumulador;

            switch (operacionPendiente)
            {
                case "+":
                    resultado += numeroActual;
                    return true;

                case "-":
                    resultado -= numeroActual;
                    return true;

                case "*":
                    resultado *= numeroActual;
                    return true;

                case "/":
                    if (numeroActual == 0)
                    {
                        MessageBox.Show(
                            "No se puede dividir por cero",
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return false;
                    }

                    resultado /= numeroActual;
                    return true;

                default:
                    return false;
            }
        }

        // =========================
        // BORRAR
        // =========================

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (iniciarNuevaEntrada)
            {
                return;
            }

            bool soloUnDigito =
                txtPantalla.Text.Length == 1 ||
                (txtPantalla.Text.Length == 2 &&
                 txtPantalla.Text.StartsWith("-"));

            if (soloUnDigito)
            {
                txtPantalla.Text = "0";
                iniciarNuevaEntrada = true;
                return;
            }

            txtPantalla.Text = txtPantalla.Text[..^1];
        }

        // =========================
        // LIMPIAR
        // =========================

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            operacionPendiente = null;
            historial = "";

            iniciarNuevaEntrada = true;

            txtPantalla.Text = "0";
            lblOperacion.Text = "Lista para calcular";
        }

        // =========================
        // CAMBIAR SIGNO
        // =========================

        private void btnMasMenos_Click(object sender, EventArgs e)
        {
            if (txtPantalla.Text == "0")
            {
                return;
            }

            txtPantalla.Text =
                txtPantalla.Text.StartsWith("-")
                ? txtPantalla.Text[1..]
                : "-" + txtPantalla.Text;
        }

        // =========================
        // UTILIDADES
        // =========================

        private bool ObtenerValorPantalla(out decimal valor)
        {
            return decimal.TryParse(txtPantalla.Text, out valor);
        }

        private static string FormatearNumero(decimal numero)
        {
            return numero.ToString("0.#############");
        }
    }
}
