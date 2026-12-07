namespace Calculadora;

public partial class MainPage : ContentPage
{
    double numero1 = 0;
    string operacion = "";
    bool nuevoNumero = true;

    public MainPage()
    {
        InitializeComponent();
    }

    // Cuando se presiona un numero
    private void BtnNumero_Clicked(object sender, EventArgs e)
    {
        Button boton = (Button)sender;

        if (nuevoNumero || lblResultado.Text == "0")
        {
            lblResultado.Text = boton.Text;
            nuevoNumero = false;
        }
        else
        {
            lblResultado.Text = lblResultado.Text + boton.Text;
        }
    }

    // Cuando se presiona el punto decimal
    private void BtnPunto_Clicked(object sender, EventArgs e)
    {
        if (nuevoNumero)
        {
            lblResultado.Text = "0.";
            nuevoNumero = false;
        }
        else if (!lblResultado.Text.Contains("."))
        {
            lblResultado.Text = lblResultado.Text + ".";
        }
    }

    // Cuando se presiona + - * /
    private void BtnOperacion_Clicked(object sender, EventArgs e)
    {
        Button boton = (Button)sender;
        numero1 = Convert.ToDouble(lblResultado.Text, System.Globalization.CultureInfo.InvariantCulture);
        operacion = boton.Text;
        nuevoNumero = true;
    }

    // Cuando se presiona =
    private async void BtnIgual_Clicked(object sender, EventArgs e)
    {
        if (operacion == "")
            return;

        double numero2 = Convert.ToDouble(lblResultado.Text, System.Globalization.CultureInfo.InvariantCulture);
        double resultado = 0;

        if (operacion == "+")
            resultado = numero1 + numero2;
        else if (operacion == "-")
            resultado = numero1 - numero2;
        else if (operacion == "*")
            resultado = numero1 * numero2;
        else if (operacion == "/")
        {
            if (numero2 == 0)
            {
                await DisplayAlertAsync("Error", "No se puede dividir para cero", "OK");
                lblResultado.Text = "0";
                operacion = "";
                nuevoNumero = true;
                return;
            }
            resultado = numero1 / numero2;
        }

        lblResultado.Text = resultado.ToString(System.Globalization.CultureInfo.InvariantCulture);
        operacion = "";
        nuevoNumero = true;
    }

    // Cuando se presiona Limpiar
    private void BtnLimpiar_Clicked(object sender, EventArgs e)
    {
        numero1 = 0;
        operacion = "";
        nuevoNumero = true;
        lblResultado.Text = "0";
    }
}
