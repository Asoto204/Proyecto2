<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reparaciones.aspx.cs" Inherits="Proyecto2.Reparaciones" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" data-bs-theme="dark">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Reparaciones - Sistema de Reparaciones</title>
    <link href="Content/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/app.css" rel="stylesheet" />
</head>
<body class="app-bg">
    <form id="form1" runat="server">
        <div class="container py-4" style="max-width: 1000px;">
            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2 class="h3 fw-light titulo-fino mb-0">Reparaciones</h2>
                <a href="Panel.aspx" class="btn btn-outline-light btn-sm px-3">&larr; Volver al panel</a>
            </div>

            <div class="panel-orbita p-4 mb-4">
                <h3 class="h5 fw-normal mb-3" style="color: #c4b5fd;">
                    <asp:Label ID="lblTituloForm" runat="server" Text="Nueva reparación" />
                </h3>
                <asp:HiddenField ID="hfReparacionID" runat="server" Value="0" />

                <div class="row g-3">
                    <div class="col-md-6">
                        <label for="ddlEquipo" class="form-label small text-secondary">Equipo</label>
                        <asp:DropDownList ID="ddlEquipo" runat="server" CssClass="form-select" />
                    </div>
                    <div class="col-md-3">
                        <label for="txtFecha" class="form-label small text-secondary">Fecha de solicitud</label>
                        <asp:TextBox ID="txtFecha" runat="server" CssClass="form-control" TextMode="Date" />
                    </div>
                    <div class="col-md-3">
                        <label for="ddlEstado" class="form-label small text-secondary">Estado</label>
                        <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select" />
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
                    <asp:GridView ID="gvReparaciones" runat="server" AutoGenerateColumns="false"
                        CssClass="table table-hover align-middle mb-0 tabla-orbita" GridLines="None" DataKeyNames="ReparacionID"
                        OnRowCommand="gvReparaciones_RowCommand" EmptyDataText="No hay reparaciones registradas.">
                        <HeaderStyle CssClass="encabezado-tabla" />
                        <EmptyDataRowStyle CssClass="text-center text-secondary p-4" />
                        <Columns>
                            <asp:BoundField DataField="ReparacionID" HeaderText="ID" />
                            <asp:BoundField DataField="NombreEquipo" HeaderText="Equipo" />
                            <asp:BoundField DataField="FechaSolicitud" HeaderText="Fecha de solicitud" DataFormatString="{0:dd/MM/yyyy}" />
                            <asp:BoundField DataField="Estado" HeaderText="Estado" />
                            <asp:TemplateField HeaderText="Acciones">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEditar" runat="server" CommandName="Editar"
                                        CommandArgument='<%# Eval("ReparacionID") %>' CssClass="btn btn-sm btn-outline-primary me-1"
                                        CausesValidation="false">Editar</asp:LinkButton>
                                    <asp:LinkButton ID="lnkEliminar" runat="server" CommandName="Eliminar"
                                        CommandArgument='<%# Eval("ReparacionID") %>' CssClass="btn btn-sm btn-outline-danger"
                                        CausesValidation="false"
                                        OnClientClick="return confirm('¿Eliminar esta reparación?');">Eliminar</asp:LinkButton>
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
