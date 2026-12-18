<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Turnos.aspx.cs" Inherits="TPINT_GRUPO_8_PR3.Turnos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Turnos</title>
     <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

        .auto-style2 {
            width: 180px;
        }

        .auto-style3 {
            width: 250px;
        }

        .auto-style4 {
            height: 35px;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblUsuario" runat="server"></asp:Label>
            &nbsp;
            <asp:LinkButton ID="lbtnCerrarSesion" runat="server" CausesValidation="False" OnClick="lbtnCerrarSesion_Click">Cerrar sesión</asp:LinkButton>
            <br />
            <asp:HyperLink ID="hlInicioAdmin" runat="server" NavigateUrl="~/InicioAdmin.aspx">Volver al menú del administrador</asp:HyperLink>
            <br />
            <asp:Label ID="lbltitulo_Turnos" runat="server"
                Font-Bold="True"
                Font-Size="X-Large"
                Text="Asignación de Turnos">
            </asp:Label>
        </div>
        <br />

        <asp:Panel ID="pnlTurno" runat="server" DefaultButton="btnAsignar">
        <table class="auto-style1">

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblEspecialidad" runat="server"
                        Text="Especialidad">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:DropDownList ID="ddlEspecialidad" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlEspecialidad_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad" InitialValue="0"
                        ValidationGroup="AsignarTurno" ErrorMessage="Seleccione una especialidad" ForeColor="Red" Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>

                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblMedico" runat="server"
                        Text="Médico">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:DropDownList ID="ddlMedico" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlMedico_SelectedIndexChanged">
                        <asp:ListItem Text="-- Seleccionar --" Value="0"/>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvMedico" runat="server" ControlToValidate="ddlMedico" InitialValue="0"
                        ValidationGroup="AsignarTurno" ErrorMessage="Seleccione un médico" ForeColor="Red" Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>

                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblFecha" runat="server"
                        Text="Fecha">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:TextBox ID="txtFecha" runat="server"
                        TextMode="Date">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFecha" runat="server" ControlToValidate="txtFecha"
                        ValidationGroup="AsignarTurno" ErrorMessage="Seleccione una fecha" ForeColor="Red" Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>

                <td>
                    <asp:Label ID="lblMensajeFecha" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblHorario" runat="server"
                        Text="Horario">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:DropDownList ID="ddlHorario" runat="server">
                        <asp:ListItem Text="-- Seleccionar --" Value="0"/>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvHorario" runat="server" ControlToValidate="ddlHorario" InitialValue="0"
                        ValidationGroup="AsignarTurno" ErrorMessage="Seleccione un horario" ForeColor="Red" Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>

                <td>&nbsp;</td>
            </tr>

        </table>
        </asp:Panel>

        <br />

        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Label ID="titulo2" runat="server"
                        Text="Buscar Paciente"
                        Font-Bold="True"
                        Font-Size="X-Large">
                    </asp:Label>
                </td>
            </tr>
        </table>

        <asp:Panel ID="pnlPaciente" runat="server" DefaultButton="btnBuscar">
        <table class="auto-style1">

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblDNI" runat="server"
                        Text="DNI del paciente">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:TextBox ID="txtDNI" runat="server">
                    </asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDNI" runat="server"
                        ControlToValidate="txtDNI" ValidationGroup="BuscarPaciente"
                        ErrorMessage="Ingrese un DNI" ForeColor="Red" Display="Dynamic">
                    </asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="revDNI" runat="server"
                        ControlToValidate="txtDNI" ValidationGroup="BuscarPaciente"
                        ValidationExpression="^\d+$"
                        ErrorMessage="El DNI solo puede tener números" ForeColor="Red" Display="Dynamic">
                    </asp:RegularExpressionValidator>
                </td>

                <td>
                    <asp:Button ID="btnBuscar" runat="server"
                        Text="Buscar" ValidationGroup="BuscarPaciente" OnClick="btnBuscar_Click" />
                </td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblPacienteEncontrado" runat="server"
                        Text="Paciente">
                    </asp:Label>
                </td>

                <td colspan="2">
                    <asp:Label ID="lblPaciente" runat="server"
                        Text="Ingrese un DNI para buscar al paciente">
                    </asp:Label>
                </td>
            </tr>

        </table>
        </asp:Panel>

        <br />

        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Button ID="btnAsignar" runat="server"
                        Text="Asignar Turno" ValidationGroup="AsignarTurno" OnClick="btnAsignar_Click" />
                </td>
            </tr>

            <tr>
                <td class="auto-style4">
                    <asp:Label ID="lblMensaje" runat="server">
                    </asp:Label>
                </td>
            </tr>
        </table>

        <br />

        <table class="auto-style1">
            <tr>
                <td>
                    <asp:Label ID="titulo3" runat="server"
                        Text="Buscar Turnos"
                        Font-Bold="True"
                        Font-Size="X-Large">
                    </asp:Label>
                </td>
            </tr>
        </table>

        <asp:Panel ID="pnlFiltros" runat="server" DefaultButton="btnAplicarFiltro">
        <table class="auto-style1">

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblBuscar" runat="server"
                        Text="Buscar">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:TextBox ID="txtBuscarTurno" runat="server"
                        Width="176px">
                    </asp:TextBox>
                </td>

                <td>
                    <asp:Button ID="btnFiltrar" runat="server"
                        Text="Buscar" ValidationGroup="FiltrarTurnos" OnClick="btnFiltrar_Click" />
                </td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblFiltroEspecialidad" runat="server"
                        Text="Especialidad">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:DropDownList ID="ddlFiltroEspecialidad" runat="server">
                    </asp:DropDownList>
                </td>

                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblFechaDesde" runat="server"
                        Text="Fecha desde">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:TextBox ID="txtFechaDesde" runat="server"
                        TextMode="Date">
                    </asp:TextBox>
                </td>

                <td>&nbsp;</td>
            </tr>

            <tr>
                <td class="auto-style2">
                    <asp:Label ID="lblFechaHasta" runat="server"
                        Text="Fecha hasta">
                    </asp:Label>
                </td>

                <td class="auto-style3">
                    <asp:TextBox ID="txtFechaHasta" runat="server"
                        TextMode="Date">
                    </asp:TextBox>
                    <asp:CompareValidator ID="cvFechas" runat="server" ControlToValidate="txtFechaHasta"
                        ControlToCompare="txtFechaDesde" Operator="GreaterThanEqual" Type="Date"
                        ErrorMessage="La fecha hasta debe ser mayor o igual a la fecha desde."
                        ForeColor="Red" Display="Dynamic" ValidationGroup="FiltrarTurnos" />
                </td>

                <td>
                    <asp:Button ID="btnAplicarFiltro" runat="server"
                        Text="Filtrar" ValidationGroup="FiltrarTurnos" OnClick="btnAplicarFiltro_Click" />
                </td>
            </tr>

        </table>
        </asp:Panel>

        <br />

        <table class="auto-style1">
            <tr>
                <td>&nbsp;</td>

                <td>
                    <asp:GridView ID="gvTurnos" runat="server"
                        AutoGenerateColumns="False"
                        ShowHeaderWhenEmpty="true"
                        EmptyDataText="No hay turnos para mostrar"
                        AllowPaging="True"
                        PageSize="10"
                        OnPageIndexChanging="gvTurnos_PageIndexChanging">

                        <Columns>

                            <asp:BoundField DataField="IdTurno"
                                HeaderText="N° Turno" />

                            <asp:BoundField DataField="Especialidad"
                                HeaderText="Especialidad" />

                            <asp:BoundField DataField="Medico"
                                HeaderText="Médico" />

                            <asp:BoundField DataField="Paciente"
                                HeaderText="Paciente" />

                            <asp:BoundField DataField="Fecha"
                                HeaderText="Fecha" DataFormatString="{0:dd/MM/yyyy}" />

                            <asp:BoundField DataField="Horario"
                                HeaderText="Horario" DataFormatString="{0:hh\:mm}" />

                        </Columns>

                    </asp:GridView>
                </td>

                <td>&nbsp;</td>
            </tr>
        </table>

    </form>
</body>
</html>
