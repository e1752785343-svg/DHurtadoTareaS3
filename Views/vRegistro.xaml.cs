namespace DHurtadoT2.Views;

public partial class vRegistro : ContentPage
{
	public vRegistro()
	{
		InitializeComponent();
	}

    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
		try
		{
			string usuario = txtUsuarioR.Text;
			string contrasena = txtContrasenaR.Text;
			Navigation.PushAsync(new vLogin(usuario, contrasena));
			DisplayAlert("Bienvido", "Usuario Registrado con Exito", "OK");
			
		}
		catch (Exception ex)
		{

			Console.WriteLine(ex.Message);
		}
    }
}