namespace DHurtadoT2.Views;

public partial class vLogin : ContentPage
{
    string usuario = " ";
    string contrasena = " ";
	public vLogin()
	{
		InitializeComponent();
	}
    public vLogin(string usuarioR, string contrasenaR)
    {
        InitializeComponent();
        this.usuario = usuarioR;
        this.contrasena = contrasenaR;
    }

    private void btnIngresar_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DHurtadoT2(usuario,contrasena));
    }

    private void btnRegistro_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vRegistro());
    }
}