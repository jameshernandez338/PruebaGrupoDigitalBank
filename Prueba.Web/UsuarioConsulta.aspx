
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UsuarioConsulta.aspx.cs" Inherits="Prueba.Web.UsuarioConsultaPage" %>
<%@ Register Src="~/Controls/Snackbar.ascx" TagPrefix="uc" TagName="Snackbar" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Consulta de usuarios</title>

    <link href="Content/css/site.css" rel="stylesheet" />
    <link href="Content/css/usuario-consulta.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <div class="contenedor">

            <!-- Encabezado -->
            <div class="encabezado">
                <div class="titulo">
                    <h1>Usuarios registrados</h1>
                    <p>Consulta y administración de usuarios del sistema.</p>
                </div>

                <a href="Usuario.aspx" class="btn-nuevo">
                    + Nuevo usuario
                </a>
            </div>

            <!-- Contenido -->
            <div class="tarjeta">

                <h2 class="tarjeta-titulo">Listado de usuarios</h2>

                <div class="tabla-contenedor">

                    <asp:GridView
                        ID="GvUsuarios"
                        runat="server"
                        AutoGenerateColumns="false"
                        DataKeyNames="Id"
                        CssClass="grilla"
                        GridLines="None"
                        EmptyDataText="No hay usuarios registrados."
                        OnRowCommand="GvUsuarios_RowCommand">

                        <Columns>

                            <asp:BoundField
                                DataField="Id"
                                HeaderText="ID" />

                            <asp:BoundField
                                DataField="Nombre"
                                HeaderText="Nombre completo" />

                            <asp:BoundField
                                DataField="FechaNacimiento"
                                HeaderText="Fecha de nacimiento"
                                DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:TemplateField HeaderText="Sexo">
                                <ItemTemplate>
                                    <%# Eval("Sexo").ToString() == "M" ? "Masculino" : "Femenino" %>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>

                                    <asp:HyperLink
                                        runat="server"
                                        Text="Editar"
                                        CssClass="accion-editar"
                                        NavigateUrl='<%# "Usuario.aspx?id=" + Eval("Id") %>' />

                                    &nbsp;

                                    <asp:LinkButton
                                        runat="server"
                                        Text="Eliminar"
                                        CssClass="accion-eliminar"
                                        CommandName="Eliminar"
                                        CommandArgument='<%# Eval("Id") %>'
                                        OnClientClick="return confirm('¿Desea eliminar este usuario?');" />

                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

        <uc:Snackbar ID="Snackbar1" runat="server" />

    </form>
</body>
</html>
