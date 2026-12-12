using System;
using System.Web.UI.WebControls;
using Prueba.Web.Controls;
using Prueba.Web.Gateways;

namespace Prueba.Web
{
    public partial class UsuarioConsultaPage : System.Web.UI.Page
    {
        private readonly IUsuarioGateway _gateway = new WcfUsuarioGateway();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) CargarGrilla();
        }

        protected void GvUsuarios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Eliminar" || !int.TryParse(e.CommandArgument?.ToString(), out var id)) return;

            try
            {
                _gateway.Eliminar(id);
                Snackbar1.Mostrar("Usuario eliminado correctamente.");
            }
            catch (Exception ex)
            {
                Snackbar1.Mostrar(ex.Message, SnackbarTipo.Error);
            }
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            try
            {
                GvUsuarios.DataSource = _gateway.Consultar();
                GvUsuarios.DataBind();
            }
            catch (Exception ex)
            {
                Snackbar1.Mostrar(ex.Message, SnackbarTipo.Error);
            }
        }
    }
}
