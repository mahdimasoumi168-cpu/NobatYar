using System.Text;
using System.Text.Json;

namespace NobatYar;
internal static class Program {
 [STAThread] static void Main() {
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
  ApplicationConfiguration.Initialize();
  Application.Run(new MainForm());
 }
}
public sealed class CaseItem {
 public Guid Id {get;set;}=Guid.NewGuid();
 public string FirstName {get;set;}="";
 public string LastName {get;set;}="";
 public string FatherName {get;set;}="";
 public string DocumentNumber {get;set;}="";
 public string Phone {get;set;}="";
 public string Status {get;set;}="جدید";
 public string TrackingCode {get;set;}="";
 public string Notes {get;set;}="";
 public DateTime Created {get;set;}=DateTime.Now;
 public string FullName => FirstName+" "+LastName;
}
public sealed class MainForm : Form {
 readonly string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NetYar","NobatYar");
 readonly BindingSource source=new();
 readonly List<CaseItem> data=new();
 readonly DataGridView grid=new();
 readonly TextBox search=new();
 readonly Label count=new(), ready=new(), booked=new();
 readonly Color blue=Color.FromArgb(36,99,170), navy=Color.FromArgb(22,48,80);
 public MainForm() {
  Text="نوبت‌یار | نت‌یار مهاجر"; Size=new Size(1200,780); MinimumSize=new Size(1000,650);
  StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(244,247,251);
  Font=new Font("Segoe UI",10); RightToLeft=RightToLeft.Yes; RightToLeftLayout=true;
  Directory.CreateDirectory(folder); LoadData(); Build(); RefreshRows();
 }
 string FilePath=>Path.Combine(folder,"cases.json");
 void LoadData(){try{if(File.Exists(FilePath))data.AddRange(JsonSerializer.Deserialize<List<CaseItem>>(File.ReadAllText(FilePath))??new());}catch{MessageBox.Show("فایل اطلاعات خوانده نشد؛ از نسخه پشتیبان استفاده کنید.");}}
 void Save(){File.WriteAllText(FilePath,JsonSerializer.Serialize(data,new JsonSerializerOptions{WriteIndented=true}));}
 Button Btn(string text,Color color){var b=new Button{Text=text,AutoSize=true,Height=38,BackColor=color,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",9,FontStyle.Bold),Padding=new Padding(12,0,12,0),Margin=new Padding(5)};b.FlatAppearance.BorderSize=0;return b;}
 void Build(){
  var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1};layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,205));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));Controls.Add(layout);
  var side=new Panel{Dock=DockStyle.Fill,BackColor=navy,Padding=new Padding(18)};layout.Controls.Add(side,0,0);
  side.Controls.Add(new Label{Text="نوبت‌یار",Dock=DockStyle.Top,Height=65,ForeColor=Color.White,Font=new Font("Segoe UI",23,FontStyle.Bold),TextAlign=ContentAlignment.MiddleRight});
  side.Controls.Add(new Label{Text="مدیریت پرونده‌ها\n\nداشبورد\n\nپرونده‌ها\n\nصف پیگیری\n\nگزارش‌ها",Dock=DockStyle.Top,Height=270,ForeColor=Color.White,Font=new Font("Segoe UI",12),TextAlign=ContentAlignment.TopRight});
  side.Controls.Add(new Label{Text="نت‌یار مهاجر  |  نسخه ۱.۰",Dock=DockStyle.Bottom,Height=40,ForeColor=Color.LightSteelBlue,TextAlign=ContentAlignment.MiddleRight});
  var main=new Panel{Dock=DockStyle.Fill,Padding=new Padding(22),BackColor=Color.FromArgb(244,247,251)};layout.Controls.Add(main,1,0);
  main.Controls.Add(new Label{Text="مدیریت نوبت‌ها",Dock=DockStyle.Top,Height=48,Font=new Font("Segoe UI",22,FontStyle.Bold),ForeColor=navy,TextAlign=ContentAlignment.MiddleRight});
  var stats=new FlowLayoutPanel{Dock=DockStyle.Top,Height=105,FlowDirection=FlowDirection.RightToLeft,WrapContents=false};
  stats.Controls.Add(Card("کل پرونده‌ها",count));stats.Controls.Add(Card("آماده پیگیری",ready));stats.Controls.Add(Card("نوبت ثبت‌شده",booked));main.Controls.Add(stats);
  var tools=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55,FlowDirection=FlowDirection.RightToLeft,WrapContents=false};
  var add=Btn("＋ پرونده جدید",blue);add.Click+=(s,e)=>Edit(null);tools.Controls.Add(add);
  var edit=Btn("ویرایش",Color.SlateGray);edit.Click+=(s,e)=>{if(Selected()!=null)Edit(Selected());};tools.Controls.Add(edit);
  var del=Btn("حذف",Color.Firebrick);del.Click+=(s,e)=>Delete();tools.Controls.Add(del);
  var imp=Btn("ورود CSV",Color.SeaGreen);imp.Click+=(s,e)=>Import();tools.Controls.Add(imp);
  var exp=Btn("خروجی CSV",Color.SeaGreen);exp.Click+=(s,e)=>Export();tools.Controls.Add(exp);main.Controls.Add(tools);
  var searchPanel=new Panel{Dock=DockStyle.Top,Height=48};search.PlaceholderText="جست‌وجوی نام، مدرک یا تلفن";search.Width=310;search.Dock=DockStyle.Right;search.TextChanged+=(s,e)=>RefreshRows();searchPanel.Controls.Add(search);main.Controls.Add(searchPanel);
  grid.Dock=DockStyle.Fill;grid.ReadOnly=true;grid.AllowUserToAddRows=false;grid.AllowUserToDeleteRows=false;grid.MultiSelect=false;grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;grid.BackgroundColor=Color.White;grid.BorderStyle=BorderStyle.None;grid.RowHeadersVisible=false;grid.RightToLeft=RightToLeft.Yes;grid.EnableHeadersVisualStyles=false;grid.ColumnHeadersDefaultCellStyle.BackColor=Color.AliceBlue;grid.RowTemplate.Height=36;
  AddCol("FullName","نام و نام خانوادگی");AddCol("FatherName","نام پدر");AddCol("DocumentNumber","شماره مدرک");AddCol("Phone","تلفن");AddCol("Status","وضعیت");AddCol("TrackingCode","کد پیگیری");
  grid.CellDoubleClick+=(s,e)=>{if(Selected()!=null)Edit(Selected());};main.Controls.Add(grid);
  main.Controls.Add(new Label{Text="ذخیره محلی روی همین رایانه | ثبت نهایی در سامانه باید از مسیر رسمی انجام شود",Dock=DockStyle.Bottom,Height=30,ForeColor=Color.DimGray,TextAlign=ContentAlignment.MiddleRight});
 }
 Panel Card(string title,Label value){var p=new Panel{Width=230,Height=85,BackColor=Color.White,Margin=new Padding(5),Padding=new Padding(12)};p.Controls.Add(new Label{Text=title,Dock=DockStyle.Top,Height=25,ForeColor=Color.Gray,TextAlign=ContentAlignment.MiddleRight});value.Dock=DockStyle.Fill;value.Font=new Font("Segoe UI",20,FontStyle.Bold);value.ForeColor=navy;value.TextAlign=ContentAlignment.MiddleRight;p.Controls.Add(value);return p;}
 void AddCol(string prop,string title)=>grid.Columns.Add(new DataGridViewTextBoxColumn{DataPropertyName=prop,HeaderText=title,SortMode=DataGridViewColumnSortMode.Automatic});
 CaseItem? Selected()=>grid.CurrentRow?.DataBoundItem as CaseItem;
 void RefreshRows(){var q=search.Text.Trim();var list=data.Where(x=>string.IsNullOrEmpty(q)||(x.FullName+x.DocumentNumber+x.Phone+x.FatherName).Contains(q,StringComparison.OrdinalIgnoreCase)).ToList();grid.DataSource=null;grid.DataSource=list;count.Text=data.Count.ToString();ready.Text=data.Count(x=>x.Status=="جدید"||x.Status=="آماده پیگیری").ToString();booked.Text=data.Count(x=>x.Status=="ثبت نوبت شد").ToString();}
 void Edit(CaseItem? old){
  using var f=new Form{Text=old==null?"پرونده جدید":"ویرایش پرونده",Size=new Size(500,590),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,RightToLeft=RightToLeft.Yes,RightToLeftLayout=true};
  var fields=new Dictionary<string,TextBox>();string[] keys={"نام","نام خانوادگی","نام پدر","شماره مدرک","شماره تماس","کد پیگیری","یادداشت"};string[] vals={old?.FirstName??"",old?.LastName??"",old?.FatherName??"",old?.DocumentNumber??"",old?.Phone??"",old?.TrackingCode??"",old?.Notes??""};
  var table=new TableLayoutPanel{Dock=DockStyle.Fill,Padding=new Padding(18),ColumnCount=2,RowCount=9};table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,35));table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,65));f.Controls.Add(table);
  for(int i=0;i<keys.Length;i++){table.Controls.Add(new Label{Text=keys[i],AutoSize=true,Anchor=AnchorStyles.Right},0,i);var t=new TextBox{Dock=DockStyle.Fill,Text=vals[i],Multiline=i==6};fields[keys[i]]=t;table.Controls.Add(t,1,i);}
  table.Controls.Add(new Label{Text="وضعیت",AutoSize=true,Anchor=AnchorStyles.Right},0,7);var st=new ComboBox{Dock=DockStyle.Fill,DropDownStyle=ComboBoxStyle.DropDownList};st.Items.AddRange(new object[]{"جدید","آماده پیگیری","در انتظار اپراتور","ثبت نوبت شد","ظرفیت تکمیل","نیازمند اصلاح","متوقف"});st.SelectedItem=old?.Status??"جدید";table.Controls.Add(st,1,7);
  var save=Btn("ذخیره پرونده",blue);save.Click+=(s,e)=>{if(string.IsNullOrWhiteSpace(fields["نام"].Text)||string.IsNullOrWhiteSpace(fields["نام خانوادگی"].Text)||string.IsNullOrWhiteSpace(fields["شماره مدرک"].Text)){MessageBox.Show("نام، نام خانوادگی و شماره مدرک الزامی است.");return;}var doc=fields["شماره مدرک"].Text.Trim();if(data.Any(x=>x.DocumentNumber==doc&&x.Id!=(old?.Id??Guid.Empty))){MessageBox.Show("شماره مدرک تکراری است.");return;}var r=new CaseItem{Id=old?.Id??Guid.NewGuid(),FirstName=fields["نام"].Text.Trim(),LastName=fields["نام خانوادگی"].Text.Trim(),FatherName=fields["نام پدر"].Text.Trim(),DocumentNumber=doc,Phone=fields["شماره تماس"].Text.Trim(),TrackingCode=fields["کد پیگیری"].Text.Trim(),Notes=fields["یادداشت"].Text,Status=st.SelectedItem?.ToString()??"جدید",Created=old?.Created??DateTime.Now};if(old==null)data.Add(r);else{data.Remove(old);data.Add(r);}Save();RefreshRows();f.DialogResult=DialogResult.OK;f.Close();};table.Controls.Add(save,0,8);table.SetColumnSpan(save,2);f.ShowDialog(this);
 }
 void Delete(){var r=Selected();if(r==null){MessageBox.Show("یک پرونده انتخاب کنید.");return;}if(MessageBox.Show("پرونده حذف شود؟","تأیید",MessageBoxButtons.YesNo)==DialogResult.Yes){data.Remove(r);Save();RefreshRows();}}
 void Import(){using var d=new OpenFileDialog{Filter="CSV UTF-8|*.csv"};if(d.ShowDialog()!=DialogResult.OK)return;int n=0;foreach(var line in File.ReadLines(d.FileName,Encoding.UTF8).Skip(1)){var p=line.Split(';');if(p.Length<5||data.Any(x=>x.DocumentNumber==p[3].Trim()))continue;data.Add(new CaseItem{FirstName=p[0],LastName=p[1],FatherName=p[2],DocumentNumber=p[3],Phone=p[4]});n++;}Save();RefreshRows();MessageBox.Show($"{n} پرونده وارد شد.");}
 void Export(){using var d=new SaveFileDialog{Filter="CSV UTF-8|*.csv",FileName="NobatYar.csv"};if(d.ShowDialog()!=DialogResult.OK)return;using var w=new StreamWriter(d.FileName,false,new UTF8Encoding(true));w.WriteLine("FirstName;LastName;FatherName;DocumentNumber;Phone;Status;TrackingCode");foreach(var x in data)w.WriteLine(string.Join(';',new[]{x.FirstName,x.LastName,x.FatherName,x.DocumentNumber,x.Phone,x.Status,x.TrackingCode}.Select(v=>v.Replace(";"," "))));MessageBox.Show("خروجی ذخیره شد.");}
}