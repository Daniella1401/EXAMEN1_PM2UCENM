namespace EXAMEN1_PM2UCENM.Views;

public partial class PageInicio : ContentPage
{
    public PageInicio()
    {
        InitializeComponent();
    }

    private async void btnVerEmpleados_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.PageListado());
    }
    private async void btnRegistrarEmpleado_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Views.PageAgregar());
    }
    private void btnSalir_Clicked(object sender, EventArgs e)
    {
#if ANDROID
    Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
#elif WINDOWS
    Application.Current.Quit();
#elif IOS
    // iOS no permite cerrar la app programáticamente
#endif
    }
}