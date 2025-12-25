using System.Reflection;

static IEnumerable<MethodInfo> AllMethods(Assembly a)
    => a.GetTypes().SelectMany(t => t.GetMethods(BindingFlags.Public|BindingFlags.Static));

var hosting = Assembly.LoadFrom(args[0]);
var apphost = Assembly.LoadFrom(args[1]);

var methods = AllMethods(hosting).Concat(AllMethods(apphost)).ToList();

void Dump(string name)
{
    Console.WriteLine($"=== {name} ===");
    foreach (var m in methods.Where(m => m.Name == name).OrderBy(m => m.DeclaringType!.FullName))
    {
        Console.WriteLine($"{m.DeclaringType!.FullName} :: {m}");
    }
    Console.WriteLine();
}

Dump("AddContainer");
Dump("AddDockerfile");
Dump("WithDockerfile");
Dump("WithHttpEndpoint");
Dump("WithReference");
Dump("WithHttpHealthCheck");
