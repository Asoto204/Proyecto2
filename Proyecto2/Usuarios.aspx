<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuarios.aspx.cs" Inherits="Proyecto2.Usuarios" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" data-bs-theme="dark">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Usuarios - Sistema de Reparaciones</title>
    <link href="Content/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/app.css" rel="stylesheet" />
</head>
<body class="app-bg">
    <form id="form1" runat="server">
        <div class="container py-4" style="max-width: 1000px;">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2 class="h3 fw-light titulo-fino mb-0">Usuarios</h2>
                <a href="Panel.aspx" class="btn btn-outline-light btn-sm px-3">&larr; Volver al panel</a>
            </div>

            <div class="panel-orbita p-4 mb-4">
                <h3 class="h5 fw-normal mb-3" style="color: #c4b5fd;">
                    <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo usuario" />
                </h3>
                <asp:HiddenField ID="hfUsuarioID" runat="server" Value="0" />

                <div class="row g-3">
                    <div class="col-md-6">
                        <label for="txtNombre" class="form-label small text-secondary">Nombre</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" MaxLength="120" />
                    </div>
                    <div class="col-md-6">
                        <label for="txtCorreo" class="form-label small text-secondary">Correo electrónico</label>
                        <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" MaxLength="150" />
                    </div>
                    <div class="col-md-4">
                        <label for="txtTelefono" class="form-label small text-secondary">Teléfono</label>
                        <asp:TextBox ID="txtTelefono" runat="server" CssClass="form-control" MaxLength="25" />
                    </div>
                    <div class="col-md-4">
                        <label for="txtClave" class="form-label small text-secondary">Contraseña</label>
                        <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" TextMode="Password" MaxLength="100" autocomplete="new-password" />
                        <asp:Label ID="lblAyudaClave" runat="server" CssClass="form-text" Text="Obligatoria para el nuevo usuario." />
                    </div>
                    <div class="col-md-4">
                        <label for="ddlRol" class="form-label small text-secondary">Rol</label>
                        <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Usuario" Text="Usuario" />
                            <asp:ListItem Value="Administrador" Text="Administrador" />
                        </asp:DropDownList>
                    </div>
                </div>

                <div class="d-flex gap-2 mt-4">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" CssClass="btn btn-primary px-4" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-outline-secondary px-4" OnClick="btnCancelar_Click" CausesValidation="false" />
                </div>

                <asp:Label ID="lblMensaje" runat="server" CssClass="alert mt-3 mb-0" />
            </div>

            <div class="panel-orbita p-2">
                <div class="table-responsive">
                    <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0 tabla-orbita" GridLines="None" DataKeyNames="UsuarioID"
                        OnRowCommand="gvUsuarios_RowCommand" EmptyDataText="No hay usuarios registrados.">
                        <HeaderStyle CssClass="encabezado-tabla" />
                        <EmptyDataRowStyle CssClass="text-center text-secondary p-4" />
                        <Columns>
                            <asp:BoundField DataField="UsuarioID" HeaderText="ID" />
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" />
                            <asp:BoundField DataField="CorreoElectronico" HeaderText="Correo electrónico" />
                            <asp:BoundField DataField="Telefono" HeaderText="Teléfono" />
                            <asp:BoundField DataField="Rol" HeaderText="Rol" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" CommandName="Editar"
                                        CommandArgument='<%# Eval("UsuarioID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false">Editar</asp:LinkButton>
                                    <asp:LinkButton ID="lnkEliminar" runat="server" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("UsuarioID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('¿Eliminar este usuario?');">Eliminar</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
