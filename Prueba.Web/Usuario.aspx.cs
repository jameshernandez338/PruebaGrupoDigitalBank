using System;
using System.Globalization;
using Prueba.Contracts;
using Prueba.Web.Controls;
using Prueba.Web.Gateways;

namespace Prueba.Web
{
    public partial class UsuarioPage : System.Web.UI.Page
    {
        private readonly IUsuarioGateway _gateway = new WcfUsuarioGateway();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (int.TryParse(Request.QueryString["id"], out var id))
                CargarParaEdicion(id);
        }

        private void CargarParaEdicion(int id)
        {
            try
            {
                var usuario = _gateway.ConsultarPorId(id);
                if (usuario == null)
                {
                    Snackbar1.Mostrar("El usuario no existe.", SnackbarTipo.Error);
                    return;
                }

                HfId.Value = usuario.Id.ToString(CultureInfo.InvariantCulture);
                TxtNombre.Text = usuario.Nombre;
                TxtFechaNacimiento.Text = usuario.FechaNacimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                DdlSexo.SelectedValue = usuario.Sexo;
                LitTitulo.Text = "Modificar usuario";
            }
            catch (Exception ex)
            {
                Snackbar1.Mostrar(ex.Message, SnackbarTipo.Error);
            }
        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!DateTime.TryParseExact(TxtFechaNacimiento.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha))
            {
                Snackbar1.Mostrar("La fecha de nacimiento no es válida.", SnackbarTipo.Error);
                return;
            }

            var usuario = new UsuarioDto
            {
                Nombre = TxtNombre.Text.Trim(),
                FechaNacimiento = fecha,
                Sexo = DdlSexo.SelectedValue
            };

            try
            {
                if (int.TryParse(HfId.Value, out var id) && id > 0)
                {
                    usuario.Id = id;
                    _gateway.Modificar(usuario);
                    Snackbar.Encolar("Usuario modificado correctamente.");
                    Response.Redirect("UsuarioConsulta.aspx", false);
                    return;
                }

                _gateway.Agregar(usuario);
                Limpiar();
                Snackbar1.Mostrar("Usuario creado correctamente.");
            }
            catch (Exception ex)
            {
                Snackbar1.Mostrar(ex.Message, SnackbarTipo.Error);
            }
        }

        protected void BtnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("UsuarioConsulta.aspx", false);
        }

        private void Limpiar()
        {
            HfId.Value = string.Empty;
            TxtNombre.Text = string.Empty;
            TxtFechaNacimiento.Text = string.Empty;
            DdlSexo.SelectedIndex = 0;
        }
    }
}
