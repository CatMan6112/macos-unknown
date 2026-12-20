using System; using System.Linq; using Mono.Cecil;
class Gen {
    static void Main(string[] a) {
        var old = ModuleDefinition.ReadModule(a[0]);
        var cur = ModuleDefinition.ReadModule(a[1]);
        // every public type the stock 0Harmony20 has that 0Harmony also has public gets a forward
        var have = cur.Types.Where(t => t.IsPublic).ToDictionary(t => t.FullName, t => t);
        Console.WriteLine("using System.Runtime.CompilerServices;");
        foreach (var t in old.Types.Where(t => t.IsPublic).OrderBy(t => t.FullName)) {
            TypeDefinition c;
            if (!have.TryGetValue(t.FullName, out c)) { Console.Error.WriteLine("missing " + t.FullName); continue; }
            var name = t.FullName;
            if (t.HasGenericParameters) {
                var tick = name.IndexOf('`');
                name = name.Substring(0, tick) + "<" + new string(',', t.GenericParameters.Count - 1) + ">";
            }
            Console.WriteLine("[assembly: TypeForwardedTo(typeof(" + name + "))]");
        }
        Console.WriteLine("[assembly: System.Reflection.AssemblyVersion(\"" + old.Assembly.Name.Version + "\")]");
    }
}
