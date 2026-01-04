using System.Diagnostics;

static void RunScenario(int totalNames, int uniquePool)
{
    IReadOnlyList<string> baseNames = [.. Enumerable.Range(0, uniquePool).Select(i => $"Name_{i}")];

    Random random = new();

    List<string> names = new(totalNames);

    for (int i = 0; i < totalNames; i++)
    {
        int index = random.Next(baseNames.Count);
        names.Add(baseNames[index]);
    }

    Console.WriteLine("Datos generados.\n");

    Stopwatch stopwatch = Stopwatch.StartNew();

    List<string> uniqueNames = [];
    List<int> counts = [];

    foreach (string name in names)
    {
        int index = uniqueNames.IndexOf(name);

        if (index == -1)
        {
            uniqueNames.Add(name);
            counts.Add(1);
        }
        else
        {
            counts[index]++;
        }
    }

    stopwatch.Stop();

    Console.WriteLine($"List + IndexOf: {stopwatch.ElapsedMilliseconds} ms.");

    Dictionary<string, int> listResult = new(uniqueNames.Count);

    for (int i = 0; i < uniqueNames.Count; i++)
        listResult[uniqueNames[i]] = counts[i];

    stopwatch.Restart();

    Dictionary<string, int> dictResult = [];

    foreach (string name in names)
    {
        if (dictResult.TryGetValue(name, out int current))
            dictResult[name] = current + 1;
        else
            dictResult[name] = 1;
    }

    stopwatch.Stop();

    Console.WriteLine($"Dictionary: {stopwatch.ElapsedMilliseconds} ms.");

    bool matchs = listResult.Count == dictResult.Count
                        && listResult.All(kv =>
                            dictResult.TryGetValue(kv.Key, out int value) && value == kv.Value);

    Console.WriteLine($"¿Resultados equivalentes? {(matchs ? "Sí" : "No")}");

    if (uniquePool <= 100)
        Console.WriteLine("Con pocos valores únicos, la lista puede competir con el diccionario.");
    else
        Console.WriteLine("Con muchos valores únicos, el diccionario escala mucho mejor.");
}

RunScenario(totalNames: 1_000_000, uniquePool: 20);

Console.WriteLine($"\n{new string('-', 60)}");

RunScenario(totalNames: 1_000_000, uniquePool: 500);

Console.WriteLine($"\n{new string('-', 60)}");

RunScenario(totalNames: 1_000_000, uniquePool: 10_000);