using System;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;

namespace Prueba.Web.Controls
{
    public enum SnackbarTipo
    {
        Exito,
        Error,
        Info
    }

    // Componente compartido de notificaciones. Uso: un control por página.
    //  - Mostrar(...)  : muestra el mensaje en la respuesta actual.
    //  - Encolar(...)  : lo guarda para mostrarlo en la siguiente página (por ejemplo, tras un redirect).
    public partial class Snackbar : UserControl
    {
        private const string SessionKey = "Snackbar.Pendiente";
        private const string CssPath = "~/Content/css/snackbar.css";
        private const string JsPath = "~/Content/js/snackbar.js";

        private string _mensaje;
        private SnackbarTipo _tipo;

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            RegistrarCss();
        }

        public void Mostrar(string mensaje, SnackbarTipo tipo = SnackbarTipo.Exito)
        {
            _mensaje = mensaje;
            _tipo = tipo;
        }

        public static void Encolar(string mensaje, SnackbarTipo tipo = SnackbarTipo.Exito)
        {
            HttpContext.Current.Session[SessionKey] = new[] { mensaje, tipo.ToString() };
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            var session = HttpContext.Current.Session;
            if (_mensaje == null && session[SessionKey] is string[] pendiente)
            {
                _mensaje = pendiente[0];
                _tipo = (SnackbarTipo)Enum.Parse(typeof(SnackbarTipo), pendiente[1]);
                session.Remove(SessionKey);
            }

            Page.ClientScript.RegisterClientScriptInclude("snackbar-js", ResolveUrl(JsPath));

            if (_mensaje == null) return;

            var script = "Snackbar.mostrar(" + ComoLiteralJs(_mensaje) + "," + ComoLiteralJs(_tipo.ToString().ToLowerInvariant()) + ");";
            Page.ClientScript.RegisterStartupScript(GetType(), "snackbar-mostrar", script, true);
        }

        private void RegistrarCss()
        {
            if (Page.Header == null) return;

            var href = ResolveUrl(CssPath);
            foreach (Control c in Page.Header.Controls)
                if (c is HtmlLink existente && existente.Href == href) return;

            var link = new HtmlLink { Href = href };
            link.Attributes["rel"] = "stylesheet";
            Page.Header.Controls.Add(link);
        }

        private static string ComoLiteralJs(string valor)
        {
            return new JavaScriptSerializer().Serialize(valor).Replace("<", "\\u003c").Replace(">", "\\u003e");
        }
    }
}
