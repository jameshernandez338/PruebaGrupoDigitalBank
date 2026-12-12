
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="Prueba.Web.UsuarioPage" %>
<%@ Register Src="~/Controls/Snackbar.ascx" TagPrefix="uc" TagName="Snackbar" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Registro de usuario</title>

    <link href="Content/css/site.css" rel="stylesheet" />
    <link href="Content/css/usuario.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <!-- Encabezado -->
            <div class="encabezado">
                <div class="encabezado-superior">
                    <h1 class="titulo">
                        <asp:Literal
                            ID="LitTitulo"
                            runat="server"
                            Text="Registro de usuario" />
                    </h1>
                    <a href="UsuarioConsulta.aspx" class="volver">
                        ← Volver a usuarios registrados
                    </a>
                </div>
                <p class="descripcion">
                    Administra la información de los usuarios del sistema.
                </p>
            </div>

            <!-- Formulario -->
            <div class="tarjeta">
                <h2 class="tarjeta-titulo">Información personal</h2>
                <p class="tarjeta-descripcion">
                    Completa los siguientes campos para registrar la información.
                </p>
                <asp:HiddenField ID="HfId" runat="server" />

                <!-- Nombre -->
                <div class="campo">
                    <asp:Label
                        ID="LblNombre"
                        runat="server"
                        AssociatedControlID="TxtNombre"
                        Text="Nombre completo" />
                    <asp:TextBox
                        ID="TxtNombre"
                        runat="server"
                        MaxLength="100"
                        placeholder="Ingrese el nombre completo" />
                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="TxtNombre"
                        CssClass="error"
                        Display="Dynamic"
                        ErrorMessage="El nombre es requerido." />
                </div>

                <!-- Fecha de nacimiento -->
                <div class="campo">
                    <asp:Label
                        ID="LblFecha"
                        runat="server"
                        AssociatedControlID="TxtFechaNacimiento"
                        Text="Fecha de nacimiento" />
                    <asp:TextBox
                        ID="TxtFechaNacimiento"
                        runat="server"
                        TextMode="Date" />
                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="TxtFechaNacimiento"
                        CssClass="error"
                        Display="Dynamic"
                        ErrorMessage="La fecha de nacimiento es requerida." />
                </div>

                <!-- Sexo -->
                <div class="campo">
                    <asp:Label
                        ID="LblSexo"
                        runat="server"
                        AssociatedControlID="DdlSexo"
                        Text="Sexo" />
                    <asp:DropDownList
                        ID="DdlSexo"
                        runat="server">
                        <asp:ListItem Value="" Text="-- Seleccione una opción --" />
                        <asp:ListItem Value="M" Text="Masculino" />
                        <asp:ListItem Value="F" Text="Femenino" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator
                        runat="server"
                        ControlToValidate="DdlSexo"
                        CssClass="error"
                        Display="Dynamic"
                        ErrorMessage="Debe seleccionar el sexo." />
                </div>

                <!-- Acciones -->
                <div class="acciones">
                    <asp:Button
                        ID="BtnCancelar"
                        runat="server"
                        Text="Cancelar"
                        CssClass="btn btn-cancelar"
                        CausesValidation="false"
                        OnClick="BtnCancelar_Click" />
                    <asp:Button
                        ID="BtnGuardar"
                        runat="server"
                        Text="Guardar usuario"
                        CssClass="btn btn-guardar"
                        OnClick="BtnGuardar_Click" />
                </div>

            </div>
        </div>
        <uc:Snackbar ID="Snackbar1" runat="server" />
    </form>
</body>
</html>
