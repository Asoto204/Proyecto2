<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Panel.aspx.cs" Inherits="Proyecto2.Panel" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" data-bs-theme="dark">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Panel Principal - Sistema de Reparaciones</title>
    <link href="Content/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/app.css" rel="stylesheet" />
</head>
<body class="app-bg">
    <form id="form1" runat="server">
        <div class="container py-4" style="max-width: 960px;">
            <div class="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-5">
                <div>
                    <h2 class="h3 fw-light titulo-fino mb-1">Sistema de Reparaciones</h2>
                    <div class="small text-secondary">
                        <asp:Label ID="lblBienvenida" runat="server" />
                    </div>
                </div>
                <asp:Button ID="btnCerrarSesion" runat="server" Text="Cerrar sesión" CssClass="btn btn-outline-light btn-sm px-3" OnClick="btnCerrarSesion_Click" />
            </div>

            <asp:Label ID="lblAviso" runat="server" CssClass="alert alert-warning mb-4" />

            <p class="text-secondary mb-4">Seleccioná el módulo con el que querés trabajar:</p>

            <div class="row g-3">
                <asp:PlaceHolder ID="phUsuariosAdmin" runat="server">
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Usuarios.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2" /><circle cx="12" cy="7" r="4" /></svg></div>
                        <h3 class="h5 fw-normal">Usuarios</h3>
                        <p class="text-secondary small mb-0">Crear, editar y eliminar usuarios del sistema.</p>
                    </a>
                </div>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="phUsuariosBloqueado" runat="server" Visible="false">
                <div class="col-12 col-sm-6 col-lg-4">
                    <div class="modulo-card modulo-pronto" aria-disabled="true">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2" /><circle cx="12" cy="7" r="4" /></svg></div>
                        <h3 class="h5 fw-normal">Usuarios <span class="insignia-pronto">Solo administradores</span></h3>
                        <p class="text-secondary small mb-0">Crear, editar y eliminar usuarios del sistema.</p>
                    </div>
                </div>
                </asp:PlaceHolder>
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Equipos.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><rect x="2" y="3" width="20" height="14" rx="2" ry="2" /><line x1="8" y1="21" x2="16" y2="21" /><line x1="12" y1="17" x2="12" y2="21" /></svg></div>
                        <h3 class="h5 fw-normal">Equipos</h3>
                        <p class="text-secondary small mb-0">Registro y consulta de equipos de clientes.</p>
                    </a>
                </div>
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Tecnicos.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z" /></svg></div>
                        <h3 class="h5 fw-normal">Técnicos</h3>
                        <p class="text-secondary small mb-0">Administración del personal técnico.</p>
                    </a>
                </div>
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Reparaciones.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><line x1="4" y1="21" x2="4" y2="14" /><line x1="4" y1="10" x2="4" y2="3" /><line x1="12" y1="21" x2="12" y2="12" /><line x1="12" y1="8" x2="12" y2="3" /><line x1="20" y1="21" x2="20" y2="16" /><line x1="20" y1="12" x2="20" y2="3" /><line x1="1" y1="14" x2="7" y2="14" /><line x1="9" y1="8" x2="15" y2="8" /><line x1="17" y1="16" x2="23" y2="16" /></svg></div>
                        <h3 class="h5 fw-normal">Reparaciones</h3>
                        <p class="text-secondary small mb-0">Control de órdenes de reparación y estados.</p>
                    </a>
                </div>
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Asignaciones.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2" /><rect x="8" y="2" width="8" height="4" rx="1" ry="1" /></svg></div>
                        <h3 class="h5 fw-normal">Asignaciones</h3>
                        <p class="text-secondary small mb-0">Asignación de técnicos a las reparaciones.</p>
                    </a>
                </div>
                <div class="col-12 col-sm-6 col-lg-4">
                    <a href="Detalles.aspx" class="modulo-card">
                        <div class="modulo-icono"><svg viewBox="0 0 24 24" aria-hidden="true"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z" /><polyline points="14 2 14 8 20 8" /><line x1="16" y1="13" x2="8" y2="13" /><line x1="16" y1="17" x2="8" y2="17" /></svg></div>
                        <h3 class="h5 fw-normal">Detalle de reparación</h3>
                        <p class="text-secondary small mb-0">Descripción y fechas del trabajo realizado.</p>
                    </a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
