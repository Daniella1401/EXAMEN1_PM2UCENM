using EXAMEN1_PM2UCENM.Model;
using System.Threading.Tasks;

namespace EXAMEN1_PM2UCENM.Views;
public partial class PageAgregar : ContentPage
{

    FileResult filefoto = null;
    public PageAgregar()
    {
        InitializeComponent();
    }
    private async Task<String> ImageBase64()
    {
        if (filefoto != null)
        {
            using (var stream = await filefoto.OpenReadAsync())
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    byte[] data = ms.ToArray();
                    return Convert.ToBase64String(data);
                }
            }
        }

        return null;
    }
    private async void btnfoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            filefoto = await MediaPicker.Default.CapturePhotoAsync();

            if (filefoto != null)
            {
                var stream = await filefoto.OpenReadAsync();
                foto.Source = ImageSource.FromStream(() => stream);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se puedo capturar imagen {ex.Message}", "OK");
        }
    }
    private async void btnagregar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nombres.Text) ||
        string.IsNullOrWhiteSpace(apellidos.Text) ||
        puesto.SelectedIndex < 0 ||
        string.IsNullOrWhiteSpace(telefono.Text) ||
        string.IsNullOrWhiteSpace(correo.Text))
        {
            await DisplayAlert("Campos incompletos", "Por favor, completa todos los campos obligatorios.", "OK");
            return;
        }

        var empleado = new Model.Empleados
        {
            Nombres = nombres.Text,
            Apellidos = apellidos.Text,
            Fecha_Ingreso = DateTime.Now.Date,
            Puesto = puesto.SelectedIndex.ToString(),
            Telefono = telefono.Text,
            Correo = correo.Text,
            Foto = await ImageBase64()
        };

        if (await App.Database.GuardarEmpleado(empleado) > 0)
        {
            await DisplayAlert("Aviso", "Empleado registrado con exito", "OK");
        }
        else
        {
            await DisplayAlert("Aviso", "Datos no Registrados", "OK");
        }

        var pagina = new Views.PageInicio();
        await Navigation.PushAsync(pagina);

    }
    private async void btnsalir_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}