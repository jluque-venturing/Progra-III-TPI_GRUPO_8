<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Informes.aspx.cs" Inherits="TPINT_GRUPO_8_PR3.Informes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Informes - Clínica</title>
    <style type="text/css">
        .seccion-informe {
            margin-top: 24px;
        }

        .tabla-informe {
            margin-top: 10px;
        }

        .fila-filtros td {
            padding-right: 15px;
            padding-bottom: 8px;
        }

        .dato-informe {
            margin-bottom: 8px;
        }

        .mensaje-informe {
            display: block;
            margin-top: 12px;
        }

        .auto-style1 {
            width: 100%;
        }

        .auto-style3 {
            width: 93px;
        }

        .auto-style4 {
            width: 133px;
        }

        .auto-style5 {
            width: 102px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblUsuario" runat="server"></asp:Label>
            <h2>Pantalla de informes</h2>
            <asp:HyperLink ID="hlInicioAdmin" runat="server" NavigateUrl="~/InicioAdmin.aspx">Volver al menú del administrador</asp:HyperLink>
            &nbsp;
            <asp:LinkButton ID="lbtnCerrarSesion" runat="server" CausesValidation="False" OnClick="lbtnCerrarSesion_Click">Cerrar sesión</asp:LinkButton>

            <h3>Seleccionar período</h3>
            <table>
                <tr class="fila-filtros">
                    <td>
                        <asp:Label ID="lblFechaDesde" runat="server" Text="Fecha desde:" AssociatedControlID="txtFechaDesde" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaDesde" runat="server" TextMode="Date" />
                    </td>
                    <td>
                        <asp:Label ID="lblFechaHasta" runat="server" Text="Fecha hasta:" AssociatedControlID="txtFechaHasta" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaHasta" runat="server" TextMode="Date" />
                    </td>
                    <td>
                        <asp:Button ID="btnGenerarInformes" runat="server" Text="Generar informes" OnClick="btnGenerarInformes_Click" />
                    </td>
                </tr>
            </table>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style3">&nbsp;</td>
                    <td class="auto-style4">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFechaDesde" Display="Dynamic" ErrorMessage="Ingrese fecha desde" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    <td class="auto-style5">&nbsp;</td>
                    <td>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtFechaHasta" Display="Dynamic" ErrorMessage="Ingrese fecha hasta" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="txtFechaDesde" ControlToValidate="txtFechaHasta" Display="Dynamic" ErrorMessage="La fecha hasta debe ser mayor o igual a la fecha desde" ForeColor="Red" Operator="GreaterThanEqual" Type="Date"></asp:CompareValidator>
                    </td>
                </tr>
            </table>
            <asp:Label ID="lblMensaje" runat="server" CssClass="mensaje-informe" />

            <asp:Panel ID="pnlResultados" runat="server" Visible="false">
            <div class="seccion-informe">
                <h3>Informe 1: Porcentajes de asistencia</h3>
                <div class="dato-informe">
                    <asp:Label ID="lblTituloTotal" runat="server" Text="Total de turnos con asistencia registrada: " />
                    <asp:Label ID="lblTotal" runat="server" Text="--" />
                </div>
                <div class="dato-informe">
                    <asp:Label ID="lblTituloPorcentajePresentes" runat="server" Text="Porcentaje de presentes: " />
                    <asp:Label ID="lblPorcentajePresentes" runat="server" Text="-- %" />
                </div>
                <div class="dato-informe">
                    <asp:Label ID="lblTituloPorcentajeAusentes" runat="server" Text="Porcentaje de ausentes: " />
                    <asp:Label ID="lblPorcentajeAusentes" runat="server" Text="-- %" />
                </div>
            </div>

            <div class="seccion-informe">
                <h3>Informe 2: Pacientes presentes</h3>
                <asp:GridView ID="gvPresentes" runat="server" AutoGenerateColumns="True" AllowPaging="True" PageSize="10" OnPageIndexChanging="gvPresentes_PageIndexChanging"
                    CssClass="tabla-informe" EmptyDataText="Sin datos cargados para el período seleccionado."
                    BorderWidth="1px" CellPadding="5" />
            </div>

            <div class="seccion-informe">
                <h3>Informe 3: Turnos por especialidad</h3>
                <div class="dato-informe">
                    <asp:Label ID="lblEspecialidadMasTurnos" runat="server"
                        Text="Especialidad con más turnos: --" />
                </div>
                <asp:GridView ID="gvTurnosPorEspecialidad" runat="server" AutoGenerateColumns="True" AllowPaging="True" PageSize="10" OnPageIndexChanging="gvTurnosPorEspecialidad_PageIndexChanging"
                    CssClass="tabla-informe" EmptyDataText="Sin datos cargados para el período seleccionado."
                    BorderWidth="1px" CellPadding="5" />
            </div>

            <div class="seccion-informe">
                <h3>Informe 4: Pacientes ausentes</h3>
                <asp:GridView ID="gvAusentes" runat="server" AutoGenerateColumns="True" AllowPaging="True" PageSize="10" OnPageIndexChanging="gvAusentes_PageIndexChanging"
                    CssClass="tabla-informe" EmptyDataText="Sin datos cargados para el período seleccionado."
                    BorderWidth="1px" CellPadding="5" />
            </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>