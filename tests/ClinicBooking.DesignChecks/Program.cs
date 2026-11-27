using System.Text.RegularExpressions;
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
var called=new Dictionary<string,HashSet<string>>();
var actualProperties=new HashSet<string>();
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
    var compilation=CSharpCompilation.Create("ClinicBooking."+project,trees,runtime,new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    foreach(var tree in trees)
    {
        var model=compilation.GetSemanticModel(tree);var nodes=tree.GetRoot().DescendantNodes().ToList();
        foreach(var p in nodes.OfType<PropertyDeclarationSyntax>())
            if(model.GetDeclaredSymbol(p) is IPropertySymbol property && classes.Contains(property.ContainingType.Name)) actualProperties.Add(Key(property));
        foreach(var m in nodes.OfType<MethodDeclarationSyntax>())
        {
            var symbol=model.GetDeclaredSymbol(m)!;string type=symbol.ContainingType.Name;
            if(classes.Contains(type)||type.StartsWith("DieuKhien")||type is "LichLamViec" or "PhienDangNhap" or "HoSoBenhNhan"||sequence.Contains(Key(symbol)))
                declared.Add(Key(symbol),Link(m.Identifier.GetLocation()));
        }
        foreach(var id in nodes.OfType<IdentifierNameSyntax>())
        {
            if(model.GetSymbolInfo(id).Symbol is not IMethodSymbol method || method.MethodKind!=MethodKind.Ordinary) continue;
            var key=Key(method);
            if(!called.TryGetValue(key,out var sites)) called[key]=sites=[];
            sites.Add(Link(id.GetLocation()));
        }
    }
}
var expected=required.Union(sequence).ToHashSet(StringComparer.Ordinal);
var errors=expected.Except(declared.Keys).Concat(declared.Keys.Except(expected)).Concat(properties.Except(actualProperties)).Concat(actualProperties.Except(properties)).ToList();
var lines=new List<string>{"# Khai báo và nơi gọi theo lớp", "", "Đối chiếu phân biệt hoa/thường trong mã C# của Domain, Application và WinForms. Cột nơi dùng gồm lời gọi trực tiếp và phương thức được gắn vào event hoặc delegate. Chạy lại bằng `dotnet run --project tests/ClinicBooking.DesignChecks` từ thư mục gốc.", "", "| Lớp và phương thức | Khai báo | Nơi dùng trong ứng dụng |", "| --- | --- | --- |"};
foreach(var (key,location) in declared)
{
    if(!called.TryGetValue(key,out var sites)) errors.Add(key+" thiếu nơi gọi");
    lines.Add($"| `{key}` | {location} | {string.Join(", ",sites??[])} |");
}
if(errors.Count>0) {Console.Error.WriteLine(string.Join(Environment.NewLine,errors));return 1;}
File.WriteAllLines("docs/design-symbols.md",lines);
Console.WriteLine($"{classes.Count} classes, {properties.Count} attributes, {required.Count} class diagram methods, {declared.Count} modeled methods with application references.");
return 0;
