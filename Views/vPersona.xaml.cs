namespace acalderonS5Online.Views;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
		try
		{
			lblMensaje.Text = "";
			App.PersonRepoitory.AddNewPerson(txtNombre.Text);
			lblMensaje.Text= App.PersonRepoitory.mensaje;
        }
		catch (Exception ex)
		{

			Console.Write("Error al agregar registro" + ex.Message);
		}
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {
		try
		{
            lblMensaje.Text = "";
			List<Models.Persona> person = App.PersonRepoitory.GetAllPeople();
			ListaPersonas.ItemsSource = person;
            lblMensaje.Text = App.PersonRepoitory.mensaje;
        }
		catch (Exception ex)
		{

            Console.Write("Error al listar registros" + ex.Message);
        }
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        try
        {
            lblMensajeElm.Text = "";
            App.PersonRepoitory.BorrarPersona(int.Parse(txtNombre.Text));
            lblMensajeElm.Text = App.PersonRepoitory.mensaje;
        }
        catch (Exception ex)
        {

            Console.Write("Error al eliminar el registro" + ex.Message);
        }

    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try
        {
            lblMensajeAct.Text = "";

            if (int.TryParse(txtNombre.Text, out int id))
            {
                // Para solicita el nuevo nombre con una ventana emergente
                string nuevoNombre = await DisplayPromptAsync("Actualizar Persona", "Ingrese el nuevo nombre:");

                if (!string.IsNullOrWhiteSpace(nuevoNombre))
                {
                    App.PersonRepoitory.UpdatePersona(id, nuevoNombre);
                    lblMensajeAct.Text = App.PersonRepoitory.mensaje;
                }
                else
                {
                    lblMensajeAct.Text = "El nombre no puede estar vacío";
                }
            }
            else
            {
                lblMensajeAct.Text = "Por favor ingrese un ID válido";
            }
        }
        catch (Exception ex)
        {

            Console.Write("Error al actualizar el registro" + ex.Message);
        }
    }
}