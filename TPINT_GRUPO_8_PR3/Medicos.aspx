<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Medicos.aspx.cs" Inherits="TPINT_GRUPO_8_PR3.Medicos" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>Médicos</title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            height: 112px;
        }
        .auto-style2 {
            height: 23px;
        }
        .auto-style9 {
            width: 179px;
            height: 26px;
        }
        .auto-style10 {
            height: 26px;
        }
        .auto-style11 {
            height: 23px;
            width: 178px;
        }
        .auto-style13 {
            width: 179px;
        }
        .auto-style14 {
            height: 23px;
            width: 179px;
        }
        .auto-style15 {
            width: 100%;
        }
        .auto-style16 {
            width: 526px;
        }
        .auto-style17 {
            width: 381px;
        }
        .auto-style19 {
            width: 311px;
        }
        .auto-style20 {
            height: 23px;
            width: 311px;
        }
        .auto-style21 {
            height: 26px;
            width: 311px;
        }
        .auto-style22 {
            height: 23px;
            width: 312px;
        }
        .auto-style23 {
            height: 30px;
        }
        .auto-style24 {
            height: 22px;
        }
        .auto-style25 {
            width: 139px;
        }
        .auto-style26 {
            height: 22px;
            width: 139px;
        }
        .auto-style27 {
            width: 245px;
        }
        .auto-style28 {
            width: 50px;
        }
        .auto-style29 {
            width: 184px;
        }
        .auto-style30 {
            width: 139px;
            height: 26px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblUsuarioLogueado" runat="server"></asp:Label>
            &nbsp;
            <asp:LinkButton ID="lbtnCerrarSesion" runat="server" CausesValidation="False" OnClick="lbtnCerrarSesion_Click">Cerrar sesión</asp:LinkButton>
            <br />
            <asp:HyperLink ID="hlInicioAdmin" runat="server" NavigateUrl="~/InicioAdmin.aspx">Volver al menú del administrador</asp:HyperLink>
            <br />
            <asp:Label ID="titulo" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Datos del Médico"></asp:Label>
        </div>
        <table class="auto-style1">
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblLegajo" runat="server" Text="Legajo"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:TextBox ID="txtLegajo" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLegajo" runat="server" ControlToValidate="txtLegajo"
                        ErrorMessage="El legajo es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                    <asp:RegularExpressionValidator ID="revLegajo" runat="server" ControlToValidate="txtLegajo"
                        ValidationExpression="^MED\d{5}$" ErrorMessage="El legajo debe tener el formato MED00000."
                        ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblDNI" runat="server" Text="DNI"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:TextBox ID="txtDNI" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDni" runat="server" ControlToValidate="txtDNI"
                        ErrorMessage="El DNI es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                    <asp:RegularExpressionValidator ID="revDni" runat="server" ControlToValidate="txtDNI"
                        ValidationExpression="^\d+$" ErrorMessage="El DNI debe contener solamente números."
                        ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style14">
                    <asp:Label ID="lblNombre" runat="server" Text="Nombre"></asp:Label>
                </td>
                <td class="auto-style20">
                    <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                        ErrorMessage="El nombre es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td class="auto-style14">
                    <asp:Label ID="lblApellido" runat="server" Text="Apellido"></asp:Label>
                </td>
                <td class="auto-style20">
                    <asp:TextBox ID="txtApellido" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvApellido" runat="server" ControlToValidate="txtApellido"
                        ErrorMessage="El apellido es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblSexo" runat="server" Text="Sexo"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:DropDownList ID="ddlSexo" runat="server">
                        <asp:ListItem Text="Seleccione..." Value="" />
                        <asp:ListItem Text="Masculino" Value="M" />
                        <asp:ListItem Text="Femenino" Value="F" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvSexo" runat="server" ControlToValidate="ddlSexo" InitialValue=""
                        ErrorMessage="Debe seleccionar un sexo." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblNacionalidad" runat="server" Text="Nacionalidad"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:TextBox ID="txtNacionalidad" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvNacionalidad" runat="server" ControlToValidate="txtNacionalidad"
                        ErrorMessage="La nacionalidad es obligatoria." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style9">
                    <asp:Label ID="lblFechaNacimiento" runat="server" Text="Fecha de Nacimiento"></asp:Label>
                </td>
                <td class="auto-style21">
                    <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvFechaNacimiento" runat="server" ControlToValidate="txtFechaNacimiento"
                        ErrorMessage="La fecha de nacimiento es obligatoria." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style10"></td>
            </tr>
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblDireccion" runat="server" Text="Dirección"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvDireccion" runat="server" ControlToValidate="txtDireccion"
                        ErrorMessage="La dirección es obligatoria." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style9">
                    <asp:Label ID="lblProvincia" runat="server" Text="Provincia"></asp:Label>
                </td>
                <td class="auto-style21">
                    <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True"
                        OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged">
                        <asp:ListItem Text="Seleccione una provincia..." Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvProvincia" runat="server" ControlToValidate="ddlProvincia" InitialValue=""
                        ErrorMessage="Debe seleccionar una provincia." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style10"></td>
            </tr>
            <tr>
                <td class="auto-style13">
                    <asp:Label ID="lblLocalidad" runat="server" Text="Localidad"></asp:Label>
                </td>
                <td class="auto-style19">
                    <asp:DropDownList ID="ddlLocalidad" runat="server">
                        <asp:ListItem Text="Seleccione una localidad..." Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvLocalidad" runat="server" ControlToValidate="ddlLocalidad" InitialValue=""
                        ErrorMessage="Debe seleccionar una localidad." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style1">
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label>
                </td>
                <td class="auto-style22">
                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
                        ErrorMessage="El email es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Ingrese un email con formato válido."
                        ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="lblTelefono" runat="server" Text="Teléfono"></asp:Label>
                </td>
                <td class="auto-style22">
                    <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvTelefono" runat="server" ControlToValidate="txtTelefono"
                        ErrorMessage="El teléfono es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                    <asp:RegularExpressionValidator ID="revTelefono" runat="server" ControlToValidate="txtTelefono"
                        ValidationExpression="^\d+$"
                        ErrorMessage="El teléfono debe contener solamente números." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td class="auto-style11">
                    <asp:Label ID="lblEspecialidad" runat="server" Text="Especialidad"></asp:Label>
                </td>
                <td class="auto-style22">
                    <asp:DropDownList ID="ddlEspecialidad" runat="server">
                        <asp:ListItem Text="Seleccione una especialidad..." Value="" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvEspecialidad" runat="server" ControlToValidate="ddlEspecialidad" InitialValue=""
                        ErrorMessage="Debe seleccionar una especialidad." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style2"></td>
            </tr>
            <tr>
                <td class="auto-style11">
                    &nbsp;</td>
                <td class="auto-style22">&nbsp;</td>
                <td class="auto-style2"></td>
            </tr>
            </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style17">
                    <asp:Label ID="titulo2" runat="server" Text="Días y Horarios de atención" Font-Bold="True" Font-Size="X-Large"></asp:Label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style16">
                    <asp:CheckBoxList ID="cblDias" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem>Lunes</asp:ListItem>
                        <asp:ListItem>Martes</asp:ListItem>
                        <asp:ListItem Value="Miercoles">Miércoles</asp:ListItem>
                        <asp:ListItem>Jueves</asp:ListItem>
                        <asp:ListItem>Viernes</asp:ListItem>
                        <asp:ListItem Value="Sabado">Sábado</asp:ListItem>
                        <asp:ListItem>Domingo</asp:ListItem>
                    </asp:CheckBoxList>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style16">
                    <asp:Label ID="lblHoraInicio" runat="server" Text="Desde"></asp:Label>
                    <asp:DropDownList ID="ddlHoraInicio" runat="server">
                        <asp:ListItem>08:00</asp:ListItem>
                        <asp:ListItem>09:00</asp:ListItem>
                        <asp:ListItem>10:00</asp:ListItem>
                        <asp:ListItem>11:00</asp:ListItem>
                        <asp:ListItem>12:00</asp:ListItem>
                        <asp:ListItem>13:00</asp:ListItem>
                        <asp:ListItem>14:00</asp:ListItem>
                        <asp:ListItem>15:00</asp:ListItem>
                        <asp:ListItem>16:00</asp:ListItem>
                        <asp:ListItem>17:00</asp:ListItem>
                        <asp:ListItem>18:00</asp:ListItem>
                        <asp:ListItem>19:00</asp:ListItem>
                        <asp:ListItem>20:00</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style16">
                    <asp:Label ID="lblHoraFin" runat="server" Text="Hasta"></asp:Label>
                    <asp:DropDownList ID="ddlHoraFin" runat="server">
                        <asp:ListItem>08:00</asp:ListItem>
                        <asp:ListItem>09:00</asp:ListItem>
                        <asp:ListItem>10:00</asp:ListItem>
                        <asp:ListItem>11:00</asp:ListItem>
                        <asp:ListItem>12:00</asp:ListItem>
                        <asp:ListItem>13:00</asp:ListItem>
                        <asp:ListItem>14:00</asp:ListItem>
                        <asp:ListItem>15:00</asp:ListItem>
                        <asp:ListItem>16:00</asp:ListItem>
                        <asp:ListItem>17:00</asp:ListItem>
                        <asp:ListItem>18:00</asp:ListItem>
                        <asp:ListItem>19:00</asp:ListItem>
                        <asp:ListItem>20:00</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <%-- Solo se muestra al dar de alta un médico; al modificar se oculta (ver ModoModificar). --%>
        <asp:Panel ID="pnlUsuarioNuevo" runat="server">
        <table class="auto-style15">
            <tr>
                <td class="auto-style23">
                    <asp:Label ID="titulo3" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Registrar usuario del nuevo médico"></asp:Label>
                </td>
                <td class="auto-style23"></td>
                <td class="auto-style23"></td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style25">
                    <asp:Label ID="lblUsuario" runat="server" Text="Ingresar Usuario"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtUsuario" runat="server" MaxLength="30" style="margin-left: 0px"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsuario"
                        ErrorMessage="El usuario es obligatorio." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style25">
                    <asp:Label ID="lblContraseña" runat="server" Text="Ingrese su contraseña"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtContraseña" runat="server" TextMode="Password" MaxLength="30"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvContraseña" runat="server" ControlToValidate="txtContraseña"
                        ErrorMessage="La contraseña es obligatoria." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style30">
                    <asp:Label ID="lblRepetirContraseña" runat="server" Text="Repetir contraseña"></asp:Label>
                </td>
                <td class="auto-style10">
                    <asp:TextBox ID="txtRepetirContraseña" runat="server" TextMode="Password" MaxLength="30"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvContraseña0" runat="server" ControlToValidate="txtRepetirContraseña"
                        ErrorMessage="Debe repetir la contraseña." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                    <asp:CompareValidator ID="cvContraseña" runat="server" ControlToValidate="txtRepetirContraseña"
                        ControlToCompare="txtContraseña" Operator="Equal" Type="String"
                        ErrorMessage="Las contraseñas no coinciden." ForeColor="Red" Display="Dynamic" ValidationGroup="AgregarMedico" />
                </td>
                <td class="auto-style10"></td>
            </tr>
        </table>
        </asp:Panel>
        <table class="auto-style15">
            <tr>
                <td class="auto-style26">&nbsp;</td>
                <td class="auto-style24">
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar Médico" CausesValidation="True" ValidationGroup="AgregarMedico" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnModificar" runat="server" Text="Modificar Médico" CausesValidation="True" ValidationGroup="AgregarMedico" OnClick="btnModificar_Click" Visible="False" />
                    <asp:Label ID="lblMensaje" runat="server" ForeColor="red"></asp:Label>
                </td>
                <td class="auto-style24"></td>
            </tr>
            <tr>
                <td class="auto-style25">&nbsp;</td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td>
                    <asp:Label ID="titulo5" runat="server" Font-Bold="true" Font-Size="X-Large" Text="Modificar usuario y contraseña"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblMedicoUsuario" runat="server" Text="Seleccione un médico en la grilla para modificar su usuario."></asp:Label>
                </td>
            </tr>
            </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style25">
                   <asp:Label ID="lblUsuarioMod" runat="server" Text="Usuario"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtUsuarioMod" runat="server" MaxLength="30"></asp:TextBox>
                </td>
                <td>
                    <asp:RequiredFieldValidator ID="rfvUsuarioMod" runat="server" ControlToValidate="txtUsuarioMod"
                        ErrorMessage="El usuario es obligatorio." Text="*" ForeColor="Red" ValidationGroup="ModificarUsuario" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style25">
                   <asp:Label ID="lblClaveMod" runat="server" Text="Contraseña"></asp:Label>
                </td>
                <td>
                        <asp:TextBox ID="txtClaveMod" runat="server" TextMode="Password" MaxLength="30"></asp:TextBox>
</td>
<td>
    <asp:RequiredFieldValidator ID="rfvClaveMod" runat="server" ControlToValidate="txtClaveMod"
        ErrorMessage="La contraseña es obligatoria." Text="*" ForeColor="Red" ValidationGroup="ModificarUsuario" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style25">
                    <asp:Label ID="lblRepetirClaveMod" runat="server" Text="Repetir contraseña"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtRepetirClaveMod" runat="server" TextMode="Password" MaxLength="30"></asp:TextBox>

                    <asp:RequiredFieldValidator ID="rfvRepetirClaveMod" runat="server" ControlToValidate="txtRepetirClaveMod"
                        ErrorMessage="Repetir la contraseña es obligatoria." Text="*" ForeColor="Red"
                        ValidationGroup="ModificarUsuario"></asp:RequiredFieldValidator>
                    <asp:CompareValidator ID="cvRepetirClaveMod" runat="server" ControlToValidate="txtRepetirClaveMod"
                        ControlToCompare="txtClaveMod" Operator="Equal" Type="String" ErrorMessage="Las contraseñas no coinciden" Text="*" ForeColor="Red"
                        ValidationGroup="ModificarUsuario"></asp:CompareValidator>
                </td>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style25">&nbsp;</td>
                <td>
                    <asp:Button ID="btnModificarUsuario" runat="server" Text="Modificar usuario" CausesValidation="true"
                        ValidationGroup="ModificarUsuario" OnClick="btnModificarUsuario_Click" />
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
    
                <td class="auto-style25">&nbsp;</td>
                <td>
                    <asp:ValidationSummary ID="vsUsuario" runat="server" ValidationGroup="ModificarUsuario" ForeColor="Red" />
                    <asp:Label ID="lblMensajeUsuario" runat="server" ForeColor="Red"></asp:Label>
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style27">
                    <asp:Label ID="titulo4" runat="server" Font-Bold="True" Font-Size="X-Large" Text="Buscar Médicos"></asp:Label>
                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td class="auto-style28">
                    <asp:Label ID="lblBuscar" runat="server" Text="Buscar"></asp:Label>
                </td>
                <td class="auto-style29">
                    <asp:TextBox ID="txtBuscar" runat="server" style="margin-left: 0px" Width="176px"></asp:TextBox>
                </td>
                <td>
                    <asp:Button ID="btnBuscar" runat="server" style="margin-left: 0px" Text="Buscar" OnClick="btnBuscar_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style28">&nbsp;</td>
                <td class="auto-style29">
                    <asp:DropDownList ID="ddlFiltrarEspecialidad" runat="server">
                        <asp:ListItem Text="Todas las especialidades" Value="" />
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" />
                </td>
            </tr>
            <tr>
                <td class="auto-style28">&nbsp;</td>
                <td class="auto-style29">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
        <table class="auto-style15">
            <tr>
                <td>&nbsp;</td>
                <td>
                    <asp:GridView ID="gvMedicos" runat="server" AutoGenerateColumns="False" ShowHeaderWhenEmpty="True" EmptyDataText="No hay médicos registrados." AllowPaging="True" PageSize="10" OnPageIndexChanging="gvMedicos_PageIndexChanging" OnSelectedIndexChanged="gvMedicos_SelectedIndexChanged" OnRowDeleting="gvMedicos_RowDeleting">
                        <Columns>
                            <asp:CommandField ShowSelectButton="True" SelectText="Seleccionar" />
                            <asp:TemplateField HeaderText="">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtnEliminar" runat="server" CommandName="Delete" Text="Eliminar"
                                        CausesValidation="False"
                                        OnClientClick="return confirm('¿Está seguro que desea eliminar el registro?');" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Legajo">
                                <ItemTemplate>
                                    <asp:Label ID="lblItLegajo" runat="server" Text='<%# Bind("Legajo") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="DNI">
                                <ItemTemplate>
                                    <asp:Label ID="lblItDni" runat="server" Text='<%# Bind("Dni") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Nombre">
                                <ItemTemplate>
                                    <asp:Label ID="lblItNombre" runat="server" Text='<%# Bind("Nombre") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Apellido">
                                <ItemTemplate>
                                    <asp:Label ID="lblItApellido" runat="server" Text='<%# Bind("Apellido") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Especialidad">
                                <ItemTemplate>
                                    <asp:Label ID="lblItEspecialidad" runat="server" Text='<%# Bind("Especialidad") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Email">
                                <ItemTemplate>
                                    <asp:Label ID="lblItEmail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Teléfono">
                                <ItemTemplate>
                                    <asp:Label ID="lblItTelefono" runat="server" Text='<%# Bind("Telefono") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Localidad">
                                <ItemTemplate>
                                    <asp:Label ID="lblItLocalidad" runat="server" Text='<%# Bind("Localidad") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Provincia">
                                <ItemTemplate>
                                    <asp:Label ID="lblItProvincia" runat="server" Text='<%# Bind("Provincia") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </form>
</body>
</html>
