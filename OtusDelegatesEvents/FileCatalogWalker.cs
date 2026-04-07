namespace OtusDelegatesEvents;

public sealed class FileCatalogWalker
{
    public event EventHandler? FileFound;

    public void Walk(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);

        if (!Directory.Exists(rootDirectory))
            throw new DirectoryNotFoundException(rootDirectory);

        foreach (string path in Directory.EnumerateFiles(
                     rootDirectory,
                     "*",
                     SearchOption.AllDirectories))
        {
            var args = new FileArgs(Path.GetFileName(path));
            FileFound?.Invoke(this, args);

            if (args.Cancel)
                break;
        }
    }
}
