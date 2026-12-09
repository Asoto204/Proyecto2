<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Equipos.aspx.cs" Inherits="Proyecto2.Equipos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" data-bs-theme="dark">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Equipos - Sistema de Reparaciones</title>
    <link href="Content/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/app.css" rel="stylesheet" />
</head>
<body class="app-bg">
    <form id="form1" runat="server">
        <div class="container py-4" style="max-width: 1000px;">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2 class="h3 fw-light titulo-fino mb-0">Equipos</h2>
                <a href="Panel.aspx" class="btn btn-outline-light btn-sm px-3">&larr; Volver al panel</a>
            </div>

            <div class="panel-orbita p-4 mb-4">
                <h3 class="h5 fw-normal mb-3" style="color: #c4b5fd;">
                    <asp:Label ID="lblTituloForm" runat="server" Text="Nuevo equipo" />
                </h3>
                <asp:HiddenField ID="hfEquipoID" runat="server" Value="0" />

                <div class="row g-3">
                    <div class="col-md-4">
                        <label for="txtTipoEquipo" class="form-label small text-secondary">Tipo de equipo</label>
                        <asp:TextBox ID="txtTipoEquipo" runat="server" CssClass="form-control" MaxLength="80" />
                    </div>
                    <div class="col-md-4">
                        <label for="txtModelo" class="form-label small text-secondary">Modelo</label>
                        <asp:TextBox ID="txtModelo" runat="server" CssClass="form-control" MaxLength="100" />
                    </div>
                    <div class="col-md-4">
                        <label for="ddlUsuario" class="form-label small text-secondary">Usuario dueño</label>
                        <asp:DropDownList ID="ddlUsuario" runat="server" CssClass="form-select" />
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
                    <asp:GridView ID="gvEquipos" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0 tabla-orbita" GridLines="None" DataKeyNames="EquipoID"
                        OnRowCommand="gvEquipos_RowCommand" EmptyDataText="No hay equipos registrados.">
                        <HeaderStyle CssClass="encabezado-tabla" />
                        <EmptyDataRowStyle CssClass="text-center text-secondary p-4" />
                        <Columns>
                            <asp:BoundField DataField="EquipoID" HeaderText="ID" />
                            <asp:BoundField DataField="TipoEquipo" HeaderText="Tipo de equipo" />
                            <asp:BoundField DataField="Modelo" HeaderText="Modelo" />
                            <asp:BoundField DataField="NombreUsuario" HeaderText="Usuario" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" CommandName="Editar"
                                        CommandArgument='<%# Eval("EquipoID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false">Editar</asp:LinkButton>
                                    <asp:LinkButton ID="lnkEliminar" runat="server" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("EquipoID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('¿Eliminar este equipo?');">Eliminar</asp:LinkButton>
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
