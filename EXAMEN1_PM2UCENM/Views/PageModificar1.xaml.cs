using EXAMEN1_PM2UCENM.Model;
using EXAMEN1_PM2UCENM.Controller;
using Microsoft.Maui.Controls;
using System;
using System.IO;
using System.Threading.Tasks;

namespace EXAMEN1_PM2UCENM.Views;

public partial class PageModificar1 : ContentPage
{
    Empleados empleado;
    FileResult filefoto;

    public PageModificar1(Empleados seleccionado)
    {
        InitializeComponent();
        empleado = seleccionado;
        CargarDatos();
    }

    private void CargarDatos()
    {
        id.Text = empleado.Id.ToString();
        nombres.Text = empleado.Nombres;
        apellidos.Text = empleado.Apellidos;
        telefono.Text = empleado.Telefono;
        correo.Text = empleado.Correo;
        puesto.SelectedItem = empleado.Puesto;
        lblFechaIngreso.Text = $"Fecha de ingreso: {empleado.Fecha_Ingreso:yyyy-MM-dd}";

        if (!string.IsNullOrEmpty(empleado.Foto))
        {
            byte[] bytes = Convert.FromBase64String(empleado.Foto);
            foto.Source = ImageSource.FromStream(() => new MemoryStream(bytes));
        }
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
            await DisplayAlert("Error", $"No se pudo capturar imagen: {ex.Message}", "OK");
        }
    }

    private async Task<string> ImageBase64()
    {
        if (filefoto != null)
        {
            using var stream = await filefoto.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            byte[] data = ms.ToArray();
            return Convert.ToBase64String(data);
        }

        return empleado.Foto;
    }

    private async void btnactualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            empleado.Nombres = nombres.Text;
            empleado.Apellidos = apellidos.Text;
            empleado.Telefono = telefono.Text;
            empleado.Correo = correo.Text;
            empleado.Puesto = puesto.SelectedItem?.ToString();
            empleado.Foto = await ImageBase64();
            var controller = new EmpleadosController();
            await controller.GuardarEmpleado(empleado);

            await DisplayAlert("Actualizado", "Empleado modificado correctamente", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo actualizar: {ex.Message}", "OK");
        }
    }

    private async void btncancelar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}