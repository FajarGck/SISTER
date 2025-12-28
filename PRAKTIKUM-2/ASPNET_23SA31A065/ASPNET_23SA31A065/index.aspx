<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="ASPNET_23SA31A065.index" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
          <table>
              <tr>
                  <td align="right">
                      Masukkan Path untuk menyimpan
                  </td>
                  <td align="right">
                      <asp:TextBox ID="txtpath" runat="server"></asp:TextBox>
                  </td>
              </tr>
              <tr>
                  <td>
                      <asp:Button ID="btnCreate" runat="server" OnClick="btnCreate_Click" Text="Create" />
                      <asp:Label ID="lblTxt" runat="server" ForeColor="red"></asp:Label>
                  </td>
              </tr>
              <tr>
                  <td></td>
                  <td>
                      <asp:FileUpload ID="fileUpload1" runat="server" />
                  </td>
              </tr>
              <tr>
                  <td></td>
                  <td>
                      <asp:Button ID="btnRead" runat="server"   OnClick="btnRead_Click" Text="Read" />
                  </td>
              </tr>
              <tr>
                  <td valign="top"> Isi Pesan: </td>
                  <td>
                      <asp:TextBox ID="TextBoxContents" runat="server"  TabIndex="0" Height="100px" TextMode="MultiLine" Width="250px">
                      </asp:TextBox>
                  </td>
              </tr>
          </table>
        </div>
    </form>
</body>
</html>
