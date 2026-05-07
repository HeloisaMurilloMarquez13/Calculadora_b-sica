namespace CalculadoraBasica
{
    public partial class Form1 : Form
    {
        private bool iniciarNuevaEntrada = true;
        private string? operacionPendiente = null;
        private decimal acumulador = 0;
        private string historial = "";

        public Form1()
        {
            InitializeComponent();
        }


        public void BotonDigito_Click(object sender, EventArgs args)
        {
            if (sender is Button boton)
            {
                AgregarAPantalla(boton.Text);
            }
        }

        private void AgregarAPantalla(string valor)
        {
            if (iniciarNuevaEntrada)
            {
                txtPantalla.Text = (valor == ".") ? "0." : valor;
                iniciarNuevaEntrada = false;
                return;
            }

            if (valor == "." && txtPantalla.Text.Contains(".")) return;

            if (txtPantalla.Text == "0" && valor != ".")
            {
                txtPantalla.Text = valor;
                return;
            }

            txtPantalla.Text += valor;

            if (operacionPendiente != null)
            {
                lblOperacion.Text = historial + txtPantalla.Text;
            }
        }
        private void BotonOperador_Click(object sender, EventArgs args)
        {
            if (sender is not Button button || button.Tag is not string nuevoOperador) return;

            if (ObtenerValorPantalla(out decimal numeroActual))
            {
                // Si no hay operación pendiente, el acumulador toma el valor actual
                if (operacionPendiente == null)
                {
                    acumulador = numeroActual;
                }
                else
                {
                    // Si ya había una operación, ejecutamos el cálculo previo antes de cambiar al nuevo operador
                    if (AplicarOperacionPendiente(numeroActual, out decimal resultado))
                    {
                        acumulador = resultado;
                    }
                }

                txtPantalla.Text = acumulador.ToString("0.#############");
                operacionPendiente = nuevoOperador;
                iniciarNuevaEntrada = true;
                historial += $"{numeroActual} {nuevoOperador} ";
                lblOperacion.Text = historial;

            }
        }

        private void btnIgual_Click(object sender, EventArgs args)
        {
            if (ObtenerValorPantalla(out decimal numeroActual) && operacionPendiente != null)
            {
                if (AplicarOperacionPendiente(numeroActual, out decimal resultado))
                {
                    // Mostrar resultado en pantalla
                    txtPantalla.Text = resultado.ToString("0.#############");

                    // Mostrar operación completa correctamente
                    lblOperacion.Text = $"{historial}{numeroActual} = {resultado}";

                    // Reiniciar estado
                    acumulador = resultado;
                    operacionPendiente = null;
                    historial = "";
                    iniciarNuevaEntrada = true;
                }
            }
        }

        public static string FormatearNumero(decimal numero)
        {
            return numero.ToString("0.#############");
        }

        private bool AplicarOperacionPendiente(decimal numeroActual, out decimal resultadoIntermedio)
        {
            resultadoIntermedio = acumulador;

            switch (operacionPendiente)
            {
                case "+":
                    resultadoIntermedio += numeroActual;
                    return true;
                case "-":
                    resultadoIntermedio -= numeroActual;
                    return true;
                case "*":
                    resultadoIntermedio *= numeroActual;
                    return true;
                case "/":
                    if (numeroActual != 0)
                    {
                        resultadoIntermedio /= numeroActual;
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("No se puede dividir por cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                default:
                    return false;
            }
        }

        private bool ObtenerValorPantalla(out decimal valor)
        {
            return decimal.TryParse(txtPantalla.Text, out valor);
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (iniciarNuevaEntrada)
            {
                return;
            }
            if (txtPantalla.Text.Length == 1 || txtPantalla.Text.Length == 2 && txtPantalla.Text.StartsWith("-"))
            {
                txtPantalla.Text = "0";
                iniciarNuevaEntrada = true;
                return;
            }
            txtPantalla.Text = txtPantalla.Text[..^1];

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumulador = 0;
            operacionPendiente = null;
            txtPantalla.Text = "0";
            lblOperacion.Text = "Lista para calcular";
        }

        private void btnMasMenos_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = (txtPantalla.Text.StartsWith("-")) ? txtPantalla.Text[1..] : "-" + txtPantalla.Text;

        }
    }
}
