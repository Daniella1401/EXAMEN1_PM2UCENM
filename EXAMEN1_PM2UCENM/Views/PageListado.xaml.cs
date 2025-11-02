using EXAMEN1_PM2UCENM.Model;
using EXAMEN1_PM2UCENM.Controller;
using Microsoft.Maui.Controls;
using System;

namespace EXAMEN1_PM2UCENM.Views;

public partial class PageListado : ContentPage
{
    EmpleadosController controller = new EmpleadosController();
    Empleados empleadoSeleccionado;

    public PageListado()
    {
        InitializeComponent();
        CargarEmpleados();
    }

    private async void CargarEmpleados()
    {
        try
        {
            var lista = await controller.GetListaEmpleados();
            listaEmpleados.ItemsSource = lista;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No se pudo cargar la lista: {ex.Message}", "OK");
        }
    }

    private void listaEmpleados_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        empleadoSeleccionado = e.CurrentSelection.FirstOrDefault() as Empleados;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CargarEmpleados();
    }

    public async void btnModificar_Clicked(object sender, EventArgs e)
    {
        if (empleadoSeleccionado == null)
        {
            await DisplayAlert("Atención", "Selecciona un empleado primero", "OK");
            return;
        }

        await Navigation.PushAsync(new PageModificar1(empleadoSeleccionado));
    }

    private async void btnVolver_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

}