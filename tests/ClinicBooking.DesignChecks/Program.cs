using System.Text.RegularExpressions;
using System.IO.Compression;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

// Run from the repository root. Resolve symbols with the SDK compiler so methods
// with the same name on two different classes have separate call-site evidence.
var catalog=File.ReadAllLines("rules/CLASS_MAP.md").Where(s=>s.StartsWith("| §5.3."));
var required=new HashSet<string>(StringComparer.Ordinal);
var properties=new HashSet<string>(StringComparer.Ordinal);
var classes=new HashSet<string>(StringComparer.Ordinal);
foreach(var row in catalog)
{
    var cells=row.Split('|');var type=cells[2].Trim().Trim('`');classes.Add(type);
    foreach(Match m in Regex.Matches(cells[3],@"`(\w+)`")) properties.Add(type+"."+m.Groups[1].Value);
    foreach(Match m in Regex.Matches(cells[4],@"(\w+)\(")) required.Add(type+"."+m.Groups[1].Value);
}
var declared=new SortedDictionary<string,string>(StringComparer.Ordinal);
var sequence=File.ReadLines("docs/design-flows.md").Select(line=>Regex.Match(line,@"^\| [\d.]+ \| `(\w+\.\w+)` \|$"))
    .Where(m=>m.Success).Select(m=>m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
var symbols = new Dictionary<string,IMethodSymbol>();
var contracts = new SortedDictionary<string,string>();
var valueTypes=new SortedDictionary<string,ITypeSymbol>();
void AddValueType(ITypeSymbol type)
{
    if(type is INamedTypeSymbol generic)
        foreach(var child in generic.TypeArguments) AddValueType(child);
    if(type.ContainingNamespace?.ToDisplayString()!="ClinicBooking.Domain" || classes.Contains(type.Name) ||
        type.Name is "EntityRows" or "PhienDangNhap" or "HoSoBenhNhan" or "LichLamViec" || !valueTypes.TryAdd(type.Name,type)) return;
    foreach(var prop in type.GetMembers().OfType<IPropertySymbol>().Where(p=>p.DeclaredAccessibility==Microsoft.CodeAnalysis.Accessibility.Public))
        AddValueType(prop.Type);
}
var called=new Dictionary<string,HashSet<string>>();
var callsFrom=new Dictionary<string,HashSet<string>>();
var actualProperties=new HashSet<string>();
var domainProperties=new Dictionary<string,IPropertySymbol>();
var classDetails=new List<string>();
var runtime=((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
    .Concat(Directory.GetFiles(AppContext.BaseDirectory,"*.dll")).DistinctBy(Path.GetFileName,StringComparer.OrdinalIgnoreCase)
    .Select(p=>MetadataReference.CreateFromFile(p)).ToArray();
string Key(ISymbol s)=>s.ContainingType.Name+"."+s.Name;
string Link(Location location)
{
    var line=location.GetLineSpan();
    var path=line.Path.Replace('\\','/');
    return $"[{Path.GetFileName(path)} L{line.StartLinePosition.Line+1}](../{path}#L{line.StartLinePosition.Line+1})";
}
foreach(var project in new[]{"Domain","Application","WinForms"})
{
    var folder="src/ClinicBooking."+project;
    var trees=Directory.GetFiles(folder,"*.cs").Select(p=>CSharpSyntaxTree.ParseText(File.ReadAllText(p),path:p)).ToList();
    var globals="global using System;global using System.Collections.Generic;global using System.IO;global using System.Linq;global using System.Threading;global using System.Threading.Tasks;";
    if(project=="WinForms") globals+="global using System.Windows.Forms;global using System.Drawing;";
    trees.Add(CSharpSyntaxTree.ParseText(globals));
    var compilation=CSharpCompilation.Create("ClinicBooking."+project,trees,runtime,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,nullableContextOptions:NullableContextOptions.Enable));
    foreach(var tree in trees)
    {
        var model=compilation.GetSemanticModel(tree);var nodes=tree.GetRoot().DescendantNodes().ToList();
        foreach(var p in nodes.OfType<PropertyDeclarationSyntax>())
            if(project=="Domain" && model.GetDeclaredSymbol(p) is IPropertySymbol property)
            {
                domainProperties[Key(property)]=property;
                if(classes.Contains(property.ContainingType.Name)) actualProperties.Add(Key(property));
            }
        foreach(var m in nodes.OfType<MethodDeclarationSyntax>())
        {
            var symbol=model.GetDeclaredSymbol(m)!;string type=symbol.ContainingType.Name;
            if(project=="Domain" && (classes.Contains(type) || type is "LichLamViec" or "PhienDangNhap" or "HoSoBenhNhan") && symbol.DeclaredAccessibility==Microsoft.CodeAnalysis.Accessibility.Public) symbols.Add(Key(symbol),symbol);
            if(classes.Contains(type)||type.StartsWith("DieuKhien")||type is "LichLamViec" or "PhienDangNhap" or "HoSoBenhNhan"||sequence.Contains(Key(symbol)))
                declared.Add(Key(symbol),Link(m.Identifier.GetLocation()));
        }
        foreach(var id in nodes.OfType<IdentifierNameSyntax>())
        {
            if(model.GetSymbolInfo(id).Symbol is not IMethodSymbol method || method.MethodKind!=MethodKind.Ordinary) continue;
            var key=Key(method);
            if(!called.TryGetValue(key,out var sites)) called[key]=sites=[];
            sites.Add(Link(id.GetLocation()));
            var caller=id.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault();
            if(caller!=null && model.GetDeclaredSymbol(caller) is IMethodSymbol callerSymbol)
            {
                var source=Key(callerSymbol);
                if(!callsFrom.TryGetValue(source,out var targets)) callsFrom[source]=targets=[];
                targets.Add(key);
            }
        }
    }
}
var expected=required.Union(sequence).ToHashSet(StringComparer.Ordinal);
var errors=expected.Except(declared.Keys).Concat(declared.Keys.Except(expected)).Concat(properties.Except(actualProperties)).Concat(actualProperties.Except(properties)).ToList();
bool Reaches(string source,string target,HashSet<string> visited)
{
    if(source==target) return true;
    return visited.Add(source) && callsFrom.TryGetValue(source,out var next) && next.Any(n=>Reaches(n,target,visited));
}
var steps=new Dictionary<string,string>();
var useCase="";
var entitySteps=new HashSet<(string Uc,string Step,string Receiver)>();
foreach(var line in File.ReadLines("docs/design-flows.md"))
{
    if(line.StartsWith("## UC")) { useCase=line.Split(' ')[1]; steps.Clear(); }
    var row=Regex.Match(line,@"^\| ([\d.]+) \| `(\w+)\.(\w+)` \|$");
    if(!row.Success) continue;
    var step=row.Groups[1].Value;
    var type=row.Groups[2].Value;
    var receiver=type+"."+row.Groups[3].Value;
    steps[step]=receiver;
    if(!classes.Contains(type) && type is not ("PhienDangNhap" or "HoSoBenhNhan" or "LichLamViec")) continue;
    entitySteps.Add((useCase,step,receiver));
    var parent=step[..step.LastIndexOf('.')];
    if(!steps.TryGetValue(parent,out var caller) || !Reaches(caller,receiver,[]))
        errors.Add($"{useCase} {step}: {caller} → {receiver}");
}
if(args.Length==1)
{
    using var file=new FileStream(args[0],FileMode.Open,FileAccess.Read,FileShare.ReadWrite | FileShare.Delete);
    using var report=new ZipArchive(file,ZipArchiveMode.Read);
    using var part=report.GetEntry("word/document.xml")!.Open();
    XNamespace w="http://schemas.openxmlformats.org/wordprocessingml/2006/main";
    var document = XDocument.Load(part);
    string Text(XElement e) => string.Concat(e.Descendants(w+"t").Select(t => t.Value)).Trim();
    var chapter=document.Descendants(w+"tr")
        .Select(row=>row.Elements(w+"tc").Select(cell=>string.Concat(cell.Descendants(w+"t").Select(t=>t.Value)).Trim()).ToArray())
        .Where(c=>c.Length==3 && Regex.IsMatch(c[0],@"^UC\d{2}$") && Regex.IsMatch(c[1],@"^\d+(\.\d+)*$"))
        .Select(c=>(Uc:c[0],Step:c[1],Receiver:c[2])).ToHashSet();
    classDetails.AddRange(["# Đối chiếu chi tiết Chương 5", "", $"Nguồn thiết kế: `{Path.GetFileName(args[0])}`. Các chữ ký C# bên dưới được đọc bằng Roslyn từ mã nguồn. [Tra bước theo use case](design-flows.md).", ""]);
    string currentClass = "";
    bool needsDescription=false;
    var chapterClasses = new HashSet<string>();
    foreach (var element in document.Descendants(w+"body").Single().Elements())
    {
        if (element.Name==w+"p")
        {
            var title=Regex.Match(Text(element),@"^5\.3\.\d+\.?\s+(?:Lớp\s+)?(\w+)",RegexOptions.IgnoreCase);
            if (title.Success)
            {
                currentClass=title.Groups[1].Value;
                classDetails.AddRange(["","## "+Text(element),""]);
                needsDescription=true;
            }
            else if(needsDescription && Text(element).Length>0)
            {
                classDetails.Add(Text(element)); needsDescription=false;
            }
            continue;
        }
        if (element.Name!=w+"tbl" || currentClass.Length==0) continue;
        var cells=element.Elements(w+"tr").Select(row=>Text(row.Elements(w+"tc").First())).ToArray();
        var meanings=element.Elements(w+"tr").Select(r=>r.Elements(w+"tc").Skip(1).FirstOrDefault() is {} cell ? Text(cell) : "").ToArray();
        if (cells.FirstOrDefault()=="Thuộc tính")
        {
            classDetails.AddRange(["", "### Thuộc tính", "", "| Thiết kế | Khai báo C# | Ý nghĩa |", "| --- | --- | --- |"]);
            for(int index=1;index<cells.Length;index++)
            {
                var pair=cells[index].Split(':',StringSplitOptions.TrimEntries);
                string code="—";
                if(pair.Length==2)
                {
                    if(domainProperties.TryGetValue(currentClass+"."+pair[0],out var prop))
                    {
                        AddValueType(prop.Type);
                        code=prop.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)+" "+prop.Name;
                        if(!MatchesType(prop.Type,pair[1])) errors.Add(currentClass+"."+pair[0]+" sai kiểu thuộc tính: "+code);
                    }
                    else errors.Add("Thiếu thuộc tính "+currentClass+"."+pair[0]);
                }
                classDetails.Add($"| {cells[index]} | {code} | {meanings[index]} |");
            }
            continue;
        }
        if (cells.FirstOrDefault()!="Phương thức") continue;
        classDetails.AddRange(["", "### Phương thức", "", "| Thiết kế | Chữ ký C# | Ý nghĩa |", "| --- | --- | --- |"]);
        chapterClasses.Add(currentClass);
        foreach (var signature in cells.Skip(1))
        {
            var parsed=Regex.Match(signature,@"^(\w+)\(([^)]*)\)(?:\s*:\s*(.+))?$");
            if (!parsed.Success) { errors.Add("Chữ ký DOCX chưa đọc được: "+signature); continue; }
            var key=currentClass+"."+parsed.Groups[1].Value;
            contracts.Add(key,signature);
            if (!symbols.TryGetValue(key,out var symbol)) { errors.Add("Thiếu "+key); continue; }
            var display=SymbolDisplayFormat.MinimallyQualifiedFormat;
            var implementation=symbol.ReturnType.ToDisplayString(display)+" "+symbol.Name+"("+string.Join(", ",symbol.Parameters.Select(p=>p.Type.ToDisplayString(display)+" "+p.Name))+")";
            classDetails.Add($"| `{signature}` | `{implementation}` · {declared[key]} | {meanings[Array.IndexOf(cells,signature)]} |");
            foreach(var t in symbol.Parameters.Select(p=>p.Type).Append(symbol.ReturnType))
                AddValueType(t);
            var parameters=parsed.Groups[2].Value.Split(',',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries);
            if (parameters.Length!=symbol.Parameters.Length) { errors.Add(key+" sai số tham số"); continue; }
            for (int i=0;i<parameters.Length;i++)
            {
                var pair=parameters[i].Split(':',StringSplitOptions.TrimEntries);
                var actual=symbol.Parameters[i];
                if (actual.Name!=pair[0] || pair.Length==2 && !MatchesType(actual.Type,pair[1]))
                    errors.Add($"{key} · {parameters[i]} → {actual.Type} {actual.Name}");
            }
            if (parsed.Groups[3].Success && !MatchesType(symbol.ReturnType,parsed.Groups[3].Value))
                errors.Add($"{key} · {parsed.Groups[3].Value} → {symbol.ReturnType}");
        }
    }
    if (chapterClasses.Count!=17) errors.Add($"Số lớp trong bảng phương thức: {chapterClasses.Count}/17");
    errors.AddRange(symbols.Keys.Where(k=>chapterClasses.Contains(k.Split('.')[0])).Except(contracts.Keys));
    errors.AddRange(chapter.Except(entitySteps).Select(s=>$"Thiếu bước trong bảng đối chiếu: {s}"));
    if (chapter.Count>0) errors.AddRange(entitySteps.Except(chapter).Select(s=>$"Bước không có trong Chương 5: {s}"));
}
var lines=new List<string>{"# Khai báo và nơi gọi theo lớp", "", "Đối chiếu phân biệt hoa/thường trong mã C# của Domain, Application và WinForms. Cột nơi dùng gồm lời gọi trực tiếp và phương thức được gắn vào event hoặc delegate. Chạy lại bằng `dotnet run --project tests/ClinicBooking.DesignChecks` từ thư mục gốc.", "", "| Lớp và phương thức | Khai báo | Nơi dùng trong ứng dụng |", "| --- | --- | --- |"};
foreach(var (key,location) in declared)
{
    if(!called.TryGetValue(key,out var sites)) errors.Add(key+" thiếu nơi gọi");
    lines.Add($"| `{key}` | {location} | {string.Join(", ",sites??[])} |");
}
if (contracts.Count>0)
{
    lines.AddRange(["", "## Chữ ký mục 5.3 của Chương 5", "", "| Lớp | Thiết kế | Chữ ký C# |", "| --- | --- | --- |"]);
    foreach (var (key,signature) in contracts)
        if (symbols.TryGetValue(key,out var s))
            lines.Add($"| {s.ContainingType.Name} | `{signature}` | `{s.ReturnType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)} {s.Name}({string.Join(", ",s.Parameters.Select(p=>p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)+" "+p.Name))})` |");
}
else if (File.Exists("docs/design-symbols.md"))
{
    var previous = File.ReadAllLines("docs/design-symbols.md");
    var index = Array.FindIndex(previous,line=>line.StartsWith("## Chữ ký mục 5.3"));
    if (index>=0) {lines.Add("");lines.AddRange(previous.Skip(index));}
}
if(errors.Count>0) {Console.Error.WriteLine(string.Join(Environment.NewLine,errors));return 1;}
File.WriteAllLines("docs/design-symbols.md",lines);
if(classDetails.Count>0)
{
    classDetails.AddRange(["","## Kiểu dữ liệu dùng trong chữ ký","", "| Kiểu | Dữ liệu C# |", "| --- | --- |"]);
    foreach(var (name,type) in valueTypes)
    {
        if(type.TypeKind==TypeKind.Enum)
        {
            classDetails.Add($"| `{name}` | {string.Join(", ",type.GetMembers().OfType<IFieldSymbol>().Where(f=>f.HasConstantValue).Select(f=>f.Name))} |");
            continue;
        }
        var fields=type.GetMembers().OfType<IPropertySymbol>().Where(p=>p.DeclaredAccessibility==Microsoft.CodeAnalysis.Accessibility.Public && !p.IsStatic);
        classDetails.Add($"| `{name}` | {string.Join(", ",fields.Select(p=>"`"+p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)+" "+p.Name+"`"))} |");
    }
    File.WriteAllLines("docs/chuong-5.md",classDetails);
}
Console.WriteLine($"{classes.Count} classes, {properties.Count} attributes, {required.Count} class diagram methods, {declared.Count} modeled methods with application references.");
Console.WriteLine($"{entitySteps.Count} entity steps reachable from the corresponding sequence controller.");
if (contracts.Count>0) Console.WriteLine($"{contracts.Count} Chapter 5 signatures verified across 17 classes.");
return 0;

static bool MatchesType(ITypeSymbol type,string specification)
{
    var parts=specification.Split(' ',StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length==2 && parts[1]=="[0..*]")
        return type.AllInterfaces.Any(i=>i.OriginalDefinition.SpecialType==SpecialType.System_Collections_Generic_IEnumerable_T &&
            i.TypeArguments[0].Name==parts[0]);
    bool optional=parts.Length==2 && parts[1]=="[0..1]";
    bool nullable=type.NullableAnnotation==NullableAnnotation.Annotated;
    if (type is INamedTypeSymbol n && n.OriginalDefinition.SpecialType==SpecialType.System_Nullable_T)
    { nullable=true; type=n.TypeArguments[0]; }
    string name=parts[0] switch { "Integer"=>"Int32", "Date"=>"DateOnly", "void"=>"Void", _=>parts[0] };
    return name==type.Name && nullable==optional;
}
