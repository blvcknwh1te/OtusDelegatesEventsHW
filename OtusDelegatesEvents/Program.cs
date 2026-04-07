using System.Text;
using OtusDelegatesEvents;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var samples = new List<MeasuredItem>
{
    new("alpha", 1.2f),
    new("beta", 4.5f),
    new("gamma", 3.1f),
};

MeasuredItem maxItem = samples.GetMax(x => x.Score);
Console.WriteLine("Максимум по делегату convertToNumber (Score):");
Console.WriteLine($"  элемент: {maxItem.Label}, значение: {maxItem.Score}");
Console.WriteLine();

string demoDir = Path.Combine(GetProjectDirectory(), "demo-catalog");
Directory.CreateDirectory(demoDir);
try
{
    File.WriteAllText(Path.Combine(demoDir, "first.txt"), "1");
    File.WriteAllText(Path.Combine(demoDir, "second.txt"), "2");
    File.WriteAllText(Path.Combine(demoDir, "third.txt"), "3");

    var walker = new FileCatalogWalker();
    int foundCount = 0;
    walker.FileFound += (_, e) =>
    {
        if (e is not FileArgs args)
            return;

        foundCount++;
        Console.WriteLine(
            $"Событие FileFound: найден файл «{args.FileName}» (#{foundCount})");

        if (foundCount >= 2)
        {
            args.Cancel = true;
            Console.WriteLine(
                "  отмена обхода из обработчика (Cancel = true)");
        }
    };

    Console.WriteLine(
        "Обход каталога (рекурсивно, с отменой после 2-го файла): "
        + demoDir);
    walker.Walk(demoDir);
    Console.WriteLine("Обход завершён.");
}
finally
{
    try
    {
        Directory.Delete(demoDir, recursive: true);
    }
    catch
    {
    }
}

static string GetProjectDirectory()
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory);
         dir != null;
         dir = dir.Parent)
    {
        if (dir.GetFiles("*.csproj").Length > 0)
            return dir.FullName;
    }

    return Directory.GetCurrentDirectory();
}

internal sealed class MeasuredItem(string label, float score)
{
    public string Label { get; } = label;
    public float Score { get; } = score;
}
