
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pacientes.aspx.cs" Inherits="TPINT_GRUPO_8_PR3.Pacientes" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Pacientes</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblUsuario" runat="server" />
            &nbsp;
            <asp:LinkButton ID="lbtnCerrarSesion" runat="server" CausesValidation="False" OnClick="lbtnCerrarSesion_Click">Cerrar sesión</asp:LinkButton>
            <br />
            <asp:HyperLink ID="hlInicioAdmin" runat="server" NavigateUrl="~/InicioAdmin.aspx">Volver al menú del administrador</asp:HyperLink>
            <h2>Datos del paciente</h2>

            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblDni" runat="server" Text="DNI:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtDni" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvDni"
                            runat="server"
                            ControlToValidate="txtDni"
                            ErrorMessage="El DNI es obligatorio."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                        <asp:RegularExpressionValidator
                            ID="revDni"
                            runat="server"
                            ControlToValidate="txtDni"
                            ValidationExpression="^\d+$"
                            ErrorMessage="El DNI debe contener solamente números."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblNombre" runat="server" Text="Nombre:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtNombre" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvNombre"
                            runat="server"
                            ControlToValidate="txtNombre"
                            ErrorMessage="El nombre es obligatorio."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblApellido" runat="server" Text="Apellido:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtApellido" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvApellido"
                            runat="server"
                            ControlToValidate="txtApellido"
                            ErrorMessage="El apellido es obligatorio."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblSexo" runat="server" Text="Sexo:" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlSexo" runat="server">
                            <asp:ListItem Text="Seleccione..." Value="" />
                            <asp:ListItem Text="Masculino" Value="M" />
                            <asp:ListItem Text="Femenino" Value="F" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvSexo"
                            runat="server"
                            ControlToValidate="ddlSexo"
                            InitialValue=""
                            ErrorMessage="Debe seleccionar un sexo."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblNacionalidad" runat="server" Text="Nacionalidad:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtNacionalidad" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvNacionalidad"
                            runat="server"
                            ControlToValidate="txtNacionalidad"
                            ErrorMessage="La nacionalidad es obligatoria."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblFechaNacimiento" runat="server" Text="Fecha de nacimiento:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date" />
                        <asp:RequiredFieldValidator
                            ID="rfvFechaNacimiento"
                            runat="server"
                            ControlToValidate="txtFechaNacimiento"
                            ErrorMessage="La fecha de nacimiento es obligatoria."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblDireccion" runat="server" Text="Dirección:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtDireccion" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvDireccion"
                            runat="server"
                            ControlToValidate="txtDireccion"
                            ErrorMessage="La dirección es obligatoria."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblEmail" runat="server" Text="Email:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmail" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ErrorMessage="El email es obligatorio."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                        <asp:RegularExpressionValidator
                            ID="revEmail"
                            runat="server"
                            ControlToValidate="txtEmail"
                            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
                            ErrorMessage="Ingrese un email con formato válido."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblTelefono" runat="server" Text="Teléfono:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtTelefono" runat="server" />
                        <asp:RequiredFieldValidator
                            ID="rfvTelefono"
                            runat="server"
                            ControlToValidate="txtTelefono"
                            ErrorMessage="El teléfono es obligatorio."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                        <asp:RegularExpressionValidator
                            ID="revTelefono"
                            runat="server"
                            ControlToValidate="txtTelefono"
                            ValidationExpression="^\d+$"
                            ErrorMessage="El teléfono debe contener solamente números."
                            ForeColor="Red"
                            Display="Dynamic"
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblProvincia" runat="server" Text="Provincia:" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlProvincia" runat="server" AutoPostBack="True"
                            OnSelectedIndexChanged="ddlProvincia_SelectedIndexChanged">
                            <asp:ListItem Text="Seleccione una provincia..." Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvProvincia"
                            runat="server"
                            ControlToValidate="ddlProvincia"
                            InitialValue=""
                            ErrorMessage="Debe seleccionar una provincia."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblLocalidad" runat="server" Text="Localidad:" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlLocalidad" runat="server">
                            <asp:ListItem Text="Seleccione una localidad..." Value="" />
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator
                            ID="rfvLocalidad"
                            runat="server"
                            ControlToValidate="ddlLocalidad"
                            InitialValue=""
                            ErrorMessage="Debe seleccionar una localidad."
                            ForeColor="Red"
                            Display="Dynamic" 
                            ValidationGroup="AgregarPaciente"/>
                    </td>
                </tr>
            </table>

            <br />

            <asp:Button
                ID="btnGuardar"
                runat="server"
                Text="Guardar"
                CausesValidation="True"
                OnClick="btnGuardar_Click" 
                ValidationGroup="AgregarPaciente"/>

            <asp:Button ID="btnLimpiar" runat="server" Text="Limpiar" CausesValidation="False" OnClick="btnLimpiar_Click" />

            <br />
            <br />

            <asp:Label ID="lblMensaje" runat="server" />

            <br />
            <br />

            <h3>Buscar pacientes</h3>

            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblBuscar" runat="server" Text="Buscar:" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtBuscar" runat="server" />
                    </td>
                    <td style="padding-left:30px">
                <asp:Label ID="lblFiltrarProvincia" runat="server" Text="Filtrar por provincia:"></asp:Label>
                    </td>
                    <td>
                    <asp:DropDownList ID="ddlFiltroProvincia" runat="server">
                <asp:ListItem Text="Todas las provincias" Value="" />
            </asp:DropDownList>
                       </td>
                    
                    <td style="padding-left:30px">
                        <asp:Label ID="lblFiltrarSexo" runat="server" Text="Filtrar por sexo:" />
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlFiltroSexo" runat="server">
                            <asp:ListItem Text="Todos" Value="" />
                            <asp:ListItem Text="Masculino" Value="M" />
                            <asp:ListItem Text="Femenino" Value="F" />
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                 <td>&nbsp;</td>
                    <td>
    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CausesValidation="False" />
</td>
                    <td>&nbsp;</td>
                     <td>&nbsp;</td>
                    <td>&nbsp;</td>
    <td>
        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" OnClick="btnFiltrar_Click" CausesValidation="False" />
    </td>
</tr>

            </table>

            <br />

            <h3>Listado de pacientes</h3>

            <asp:GridView
            ID="gvPacientes"
            runat="server"
            AutoGenerateColumns="False"
            AutoGenerateEditButton="False"
            ShowHeaderWhenEmpty="True"
            EmptyDataText="No hay pacientes registrados."
            AllowPaging="True"
            PageSize="10"
            OnPageIndexChanging="gvPacientes_PageIndexChanging"
            OnSelectedIndexChanged="gvPacientes_SelectedIndexChanged"
            OnRowEditing="gvPacientes_RowEditing"
            OnRowCancelingEdit="gvPacientes_RowCancelingEdit"
            OnRowUpdating="gvPacientes_RowUpdating"
            OnRowDeleting="gvPacientes_RowDeleting"
            OnRowDataBound="gvPacientes_RowDataBound">
                <Columns>
                    <asp:TemplateField HeaderText="">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSeleccionar" runat="server" CommandName="Select" Text="Seleccionar" CausesValidation="False" />
                            <asp:LinkButton ID="lbtnEditar" runat="server" CommandName="Edit" Text="Editar" CausesValidation="False" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:LinkButton ID="lbtnActualizar" runat="server" CommandName="Update" Text="Actualizar" CausesValidation="True" ValidationGroup="EditarPaciente" />
                            <asp:LinkButton ID="lbtnCancelar" runat="server" CommandName="Cancel" Text="Cancelar" CausesValidation="False" />
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnEliminar" runat="server" CommandName="Delete" Text="Eliminar"
                                CausesValidation="False"
                                OnClientClick="return confirm('¿Está seguro que desea eliminar el registro?');" />
                        </ItemTemplate>
                        <EditItemTemplate>
                        </EditItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DNI">
                        <ItemTemplate>
                            <asp:Label ID="lblDni" runat="server" Text='<%# Bind("Dni") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:Label ID="lblDniEditar" runat="server" Text='<%# Bind("Dni") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Nombre">
                        <ItemTemplate>
                            <asp:Label ID="lblNombre" runat="server" Text='<%# Bind("Nombre") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNombreEditar" runat="server" Text='<%# Bind("Nombre") %>' />
                            <asp:RequiredFieldValidator ID="rfvNombreEditar" runat="server" ControlToValidate="txtNombreEditar" ErrorMessage="El nombre es obligatorio."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Apellido">
                        <ItemTemplate>
                            <asp:Label ID="lblApellido" runat="server" Text='<%# Bind("Apellido") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtApellidoEditar" runat="server" Text='<%# Bind("Apellido") %>' />
                            <asp:RequiredFieldValidator ID="rfvApellidoEditar" runat="server" ControlToValidate="txtApellidoEditar" ErrorMessage="El apellido es obligatorio."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Sexo">
                        <ItemTemplate>
                            <asp:Label ID="lblSexo" runat="server" Text='<%# Bind("Sexo") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlSexoEditar" runat="server" SelectedValue='<%# Bind("Sexo") %>'>
                                <asp:ListItem Text="Masculino" Value="M" />
                                <asp:ListItem Text="Femenino" Value="F" />
                                </asp:DropDownList>
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Nacionalidad">
                        <ItemTemplate>
                            <asp:Label ID="lblNacionalidad" runat="server" Text='<%# Bind("Nacionalidad") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtNacionalidadEditar" runat="Server" Text='<%# Bind("Nacionalidad") %>'/>
                            <asp:RequiredFieldValidator ID="rfvNacionalidadEditar" runat="server" ControlToValidate="txtNacionalidadEditar" ErrorMessage="La nacionalidad es obligatoria."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Fecha de nacimiento">
                        <ItemTemplate>
                            <asp:Label ID="lblFechaNacimiento" runat="server" Text='<%# Bind("FechaNacimiento", "{0:dd/MM/yyyy}") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtFechaNacimientoEditar" runat="server" TextMode="Date" Text='<%# Bind("FechaNacimiento", "{0:yyyy-MM-dd}") %>' />
                            <asp:RequiredFieldValidator ID="rfvFechaNacimientoEditar" runat="server" ControlToValidate="txtFechaNacimientoEditar" ErrorMessage="La fecha de nacimiento es obligatoria."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Dirección">
                        <ItemTemplate>
                            <asp:Label ID="lblDireccion" runat="server" Text='<%# Bind("Direccion") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtDireccionEditar" runat="server" Text='<%# Bind("Direccion") %>' />
                            <asp:RequiredFieldValidator ID="rfvDireccionEditar" runat="server" ControlToValidate="txtDireccionEditar" ErrorMessage="La dirección es obligatoria."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Email">
                        <ItemTemplate>
                            <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("Email") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEmailEditar" runat="server" Text='<%# Bind("Email") %>' />
                            <asp:RequiredFieldValidator ID="rfvEmailEditar" runat="server" ControlToValidate="txtEmailEditar" ErrorMessage="El email es obligatorio."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                            <asp:RegularExpressionValidator ID="revEmailEditar" runat="server" ControlToValidate="txtEmailEditar"
                                ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Ingrese un email con formato válido."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Teléfono">
                        <ItemTemplate>
                            <asp:Label ID="lblTelefono" runat="server" Text='<%# Bind("Telefono") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtTelefonoEditar" runat="server" Text = '<%# Bind("Telefono") %>' />
                            <asp:RequiredFieldValidator ID="rfvTelefonoEditar" runat="server" ControlToValidate="txtTelefonoEditar" ErrorMessage="El teléfono es obligatorio."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                            <asp:RegularExpressionValidator ID="revTelefonoEditar" runat="server" ControlToValidate="txtTelefonoEditar"
                                ValidationExpression="^\d+$" ErrorMessage="El teléfono debe contener solamente números."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Localidad">
                        <ItemTemplate>
                            <asp:Label ID="lblLocalidad" runat="server" Text='<%# Bind("Localidad") %>' />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:DropDownList ID="ddlLocalidadEditar" runat="server" > </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvLocalidadEditar" runat="server" ControlToValidate="ddlLocalidadEditar" InitialValue="" ErrorMessage="Debe seleccionar una localidad."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Provincia">
                        <ItemTemplate>
                            <asp:Label ID="lblProvincia" runat="server" Text='<%# Bind("Provincia") %>' />
                        </ItemTemplate>
                            <EditItemTemplate>
                                <asp:DropDownList ID="ddlProvinciaEditar" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProvinciaEditar_SelectedIndexChanged"> </asp:DropDownList> 
                            <asp:RequiredFieldValidator ID="rfvProvinciaEditar" runat="server" ControlToValidate="ddlProvinciaEditar" InitialValue="" ErrorMessage="Debe seleccionar una provincia."
                                ForeColor="Red" Display="Dynamic" ValidationGroup="EditarPaciente" />
                            </EditItemTemplate>
                    </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>