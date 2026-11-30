using System.Security.Cryptography;
using System.Text;
using System.IO;
using Microsoft.Win32;
using System.Windows.Forms;
namespace MusicApp;
internal static class LicenseGate {
 static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AutoMaoSonLicense");
 static readonly string FileName=Path.Combine(Folder,"license.txt");
 static DateTimeOffset expiry;
 static string Machine(){using var k=Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(k?.GetValue("MachineGuid")?.ToString()??throw new InvalidOperationException("Không đọc được mã máy"))));}
 public static bool Valid()=>DateTimeOffset.UtcNow<expiry;
 static bool Check(string key){try{var a=key.Trim().Split('.');if(a.Length!=2)return false;var data=Convert.FromBase64String(a[0]);using var rsa=RSA.Create();using var stream=typeof(LicenseGate).Assembly.GetManifestResourceStream("Music.public.pem")??typeof(LicenseGate).Assembly.GetManifestResourceStream("MusicApp.public.pem")??throw new Exception();using var reader=new StreamReader(stream);rsa.ImportFromPem(reader.ReadToEnd());if(!rsa.VerifyData(data,Convert.FromBase64String(a[1]),HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1))return false;var fields=Encoding.UTF8.GetString(data).Split('|');if(fields.Length!=3||fields[0]!=Machine()||fields[2]!="AutoMaoSon-v1")return false;expiry=DateTimeOffset.FromUnixTimeSeconds(long.Parse(fields[1],System.Globalization.CultureInfo.InvariantCulture));return Valid();}catch{return false;}}
 public static bool Activate(){try{if(File.Exists(FileName)&&Check(File.ReadAllText(FileName)))return true;}catch{}string machine;try{machine=Machine();}catch(Exception e){MessageBox.Show(e.Message,"Auto Mao Sơn");return false;}using var f=new Form{Text="Kích hoạt Auto Mao Sơn",Width=560,Height=300,StartPosition=FormStartPosition.CenterScreen};var panel=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(12)};f.Controls.Add(panel);panel.Controls.Add(new Label{Text="Mã máy (gửi cho quản trị viên):",AutoSize=true});panel.Controls.Add(new TextBox{Text=machine,ReadOnly=true,Width=500});panel.Controls.Add(new Label{Text="Nhập mã kích hoạt:",AutoSize=true});var input=new TextBox{Width=500,Height=90,Multiline=true};panel.Controls.Add(input);var b=new Button{Text="Kích hoạt",Width=120};panel.Controls.Add(b);b.Click+=(_,_)=>{if(!Check(input.Text)){MessageBox.Show("Key không hợp lệ, sai máy hoặc hết hạn.");return;}try{Directory.CreateDirectory(Folder);File.WriteAllText(FileName,input.Text.Trim());f.DialogResult=DialogResult.OK;}catch(Exception e){MessageBox.Show(e.Message);}};return f.ShowDialog()==DialogResult.OK;}
}
