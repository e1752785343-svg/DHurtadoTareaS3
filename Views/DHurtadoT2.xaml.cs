namespace DHurtadoT2.Views;

public partial class DHurtadoT2 : ContentPage
{
    double parcial1 = 0;
    double parcial2 = 0;
    public DHurtadoT2(string usuario, string contrasena)
    {
        InitializeComponent();

        DisplayAlert("Bienvenido", "Usuario: " + usuario +"\n" + "Contrasena: " + contrasena+"\n"+ "Usuario Conectado   ", "OK");
    }

    private void btnParcial1_Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(entrySeg1.Text, out double segui) &&
                double.TryParse(entryExam1.Text, out double exam))
        {
            if (segui >= 0.1 && segui <= 10 && exam >= 0.1 && exam <= 10)
            {
                parcial1 = (segui * 0.3) + (exam * 0.2);
                lblResultadoParcial1.Text = parcial1.ToString("0.00");
            }
            else
                DisplayAlert("Error", "Las notas deben estar entre 0.1 y 10", "OK");
        }

    }

    private void btnParcial2_Clicked(object sender, EventArgs e)
    {
        if (double.TryParse(entrySeg2.Text, out double seg) &&
                double.TryParse(entryExam2.Text, out double exam))
        {
            if (seg >= 0.1 && seg <= 10 && exam >= 0.1 && exam <= 10)
            {
                parcial2 = (seg * 0.3) + (exam * 0.2);
                lblResultadoParcial2.Text = parcial2.ToString("0.00");
            }
            else
                DisplayAlert("Error", "Las notas deben estar entre 0.1 y 10", "OK");
        }

    }

    private void btnFinal_Clicked(object sender, EventArgs e)
    {
        double notaFinal = parcial1 + parcial2;
        lblNotaFinal.Text = notaFinal.ToString("0.00");

    }

    private void btnEstado_Clicked(object sender, EventArgs e)
    {
        string nombre = pickerNombre.SelectedItem?.ToString() ?? "Sin nombre";
        double notaFinal = double.Parse(lblNotaFinal.Text);
        string estado;

        if (notaFinal >= 7)
            estado = "Aprobado";
        else if (notaFinal >= 5 && notaFinal <= 6.9)
            estado = "Complementario";
        else
            estado = "Reprobado";

        DisplayAlert("Resultado Final",
            $"Nombre: {nombre}\n" +
            $"Parcial 1: {lblResultadoParcial1.Text}\n" +
            $"Parcial 2: {lblResultadoParcial2.Text}\n" +
            $"Nota Final: {lblNotaFinal.Text}\n" +
            $"Estado: {estado}",
            "Cerrar");
    }
}
