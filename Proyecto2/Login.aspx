<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Proyecto2.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" data-bs-theme="dark">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Iniciar Sesión - Sistema de Reparaciones</title>
    <link href="Content/bootstrap/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/app.css" rel="stylesheet" />
    <link href="Content/login.css" rel="stylesheet" />
</head>
<body class="login-split">
    <form id="form1" runat="server">
        <div class="container-fluid p-0">
            <div class="row g-0 min-vh-100">
                <div class="col-md-6 d-none d-md-flex flex-column align-items-center justify-content-center login-foto">
                    <div class="anillo mb-4"></div>
                    <h1 class="h3 fw-light titulo-fino mb-2">Sistema de Reparaciones</h1>
                    <p class="text-secondary small mb-0">Gestión de equipos, técnicos y reparaciones</p>
                </div>

                <div class="col-md-6 d-flex align-items-center justify-content-center p-4">
                    <div class="login-caja">
                        <h2 class="login-titulo">¡Bienvenido de nuevo!</h2>

                        <div class="mb-3">
                            <label for="txtCorreo" class="visually-hidden">Correo electrónico</label>
                            <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control login-pill" TextMode="Email" placeholder="Correo electrónico" />
                        </div>

                        <div class="mb-3">
                            <label for="txtClave" class="visually-hidden">Contraseña</label>
                            <asp:TextBox ID="txtClave" runat="server" CssClass="form-control login-pill" TextMode="Password" placeholder="Contraseña" />
                        </div>

                        <div class="form-check mb-3">
                            <input type="checkbox" class="form-check-input" id="chkRecordar" runat="server" />
                            <label class="form-check-label" for="chkRecordar">Recordar mi correo</label>
                        </div>

                        <asp:Button ID="btnIngresar" runat="server" Text="Ingresar" CssClass="btn btn-primary login-boton w-100" OnClick="btnIngresar_Click" />

                        <asp:LinkButton ID="lnkOlvido" runat="server" CssClass="login-enlace" OnClick="lnkOlvido_Click" CausesValidation="false">¿Olvidaste tu contraseña?</asp:LinkButton>

                        <asp:Label ID="lblMensaje" runat="server" CssClass="alert alert-danger text-center mt-3 mb-0" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
