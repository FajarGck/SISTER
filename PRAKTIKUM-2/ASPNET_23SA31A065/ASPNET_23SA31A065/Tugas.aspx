<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Tugas.aspx.cs" Inherits="ASPNET_23SA31A065.Tugas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Input Nilai Mahasiswa</title>
    <style>
        body { font-family: Arial, sans-serif; }
        table { border-collapse: collapse; }
        td { padding: 5px; }
        .label-cell { text-align: right; font-weight: bold; }
    </style>

</head>
<body>
    <form id="form99" runat="server">
       <div>
            <h2>Form Input Nilai Mahasiswa</h2>
            <table>
                <tr>
                    <td class="label-cell">Path Penyimpanan File :</td>
                    <td><asp:TextBox ID="txtPath" runat="server" Width="500px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="label-cell">Nama Mahasiswa :</td>
                    <td><asp:TextBox ID="txtNama" runat="server" Width="250px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="label-cell">NIM :</td>
                    <td><asp:TextBox ID="txtNim" runat="server" Width="250px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="label-cell">Mata Kuliah :</td>
                    <td><asp:TextBox ID="txtMatkul" runat="server" Width="250px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td class="label-cell">Nilai :</td>
                    <td><asp:TextBox ID="txtNilai" runat="server" Width="100px"></asp:TextBox></td>
                </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btnSimpan" runat="server" OnClick="btnSimpan_Click" Text="Simpan Nilai" />
                        <br />
                        <asp:Label ID="lblStatus" runat="server" ForeColor="Green"></asp:Label>
                    </td>
                </tr>
            </table>

            <hr />

            <h2>Baca File Nilai</h2>
            <table>
                 <tr>
                    <td class="label-cell">Pilih File Nilai :</td>
                    <td><asp:FileUpload ID="fileupload1" runat="server" /></td>
                </tr>
                <tr>
                    <td></td>
                    <td><asp:Button ID="btnRead" runat="server" OnClick="btnRead_Click" Text="Baca File" /></td>
                </tr>
                <tr>
                    <td valign="top" class="label-cell">Isi File :</td>
                    <td>
                        <asp:TextBox ID="textBoxContents" runat="server" Height="200px" TextMode="Multiline" Width="400px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>

    </form>
</body>
</html>
