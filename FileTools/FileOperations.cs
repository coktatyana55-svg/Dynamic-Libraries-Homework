using System.IO.Enumeration;
using System.Text.RegularExpressions;

namespace FileTools;

// Завдання 4. Створіть DLL зі статичними методами копіювання файлів і
// директорій, видалення за іменем, набором імен і маскою та перенесення файлу.
public static class FileOperations
{
    public static void CopyFile(string source, string destination) => File.Copy(source, destination);

    public static void CopyDirectory(string source, string destination)
    {
        var sourcePath = Path.GetFullPath(source);
        var destinationPath = Path.GetFullPath(destination);
        var relativePath = Path.GetRelativePath(sourcePath, destinationPath);
        if (!Path.IsPathRooted(relativePath) && relativePath != ".." &&
            !relativePath.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
        {
            throw new IOException("Папка призначення має бути поза вихідною папкою.");
        }

        CopyDirectoryContents(new DirectoryInfo(sourcePath), destinationPath);
    }

    private static void CopyDirectoryContents(DirectoryInfo source, string destination)
    {
        if (!source.Exists)
            throw new DirectoryNotFoundException(source.FullName);

        Directory.CreateDirectory(destination);
        foreach (var entry in source.EnumerateFileSystemInfos("*", ScanOptions(false)))
        {
            var target = Path.Combine(destination, entry.Name);
            if (entry is DirectoryInfo directory)
                CopyDirectoryContents(directory, target);
            else
                CopyFile(entry.FullName, target);
        }
    }

    public static void DeleteFile(string directory, string name)
    {
        File.Delete(Path.Combine(directory, ValidateName(name)));
    }

    public static void DeleteFiles(string directory, string[] names)
    {
        var validatedNames = names.Select(ValidateName).ToArray();
        foreach (var name in validatedNames)
            File.Delete(Path.Combine(directory, name));
    }

    public static int DeleteByMask(string directory, string mask)
    {
        if (string.IsNullOrWhiteSpace(mask) || mask.Contains('/') || mask.Contains('\\'))
            throw new ArgumentException("Вкажіть маску імені файлу.", nameof(mask));

        var files = Directory.EnumerateFiles(directory, "*", ScanOptions(false))
            .Where(file => FileSystemName.MatchesSimpleExpression(mask, Path.GetFileName(file),
                ignoreCase: OperatingSystem.IsWindows()))
            .ToArray();
        foreach (var file in files)
            File.Delete(file);
        return files.Length;
    }

    public static void MoveFile(string source, string destination) => File.Move(source, destination);

    // Завдання 5. Додайте пошук слова у файлі та папці. Збережіть результати
    // кожного пошуку у файлі звіту.
    public static int SearchFile(string file, string word, string reportPath)
    {
        return WriteSearchReport([Path.GetFullPath(file)], word, reportPath);
    }

    public static int SearchDirectory(string directory, string word, string reportPath)
    {
        var files = Directory.EnumerateFiles(Path.GetFullPath(directory), "*", ScanOptions(true))
            .OrderBy(path => path, StringComparer.Ordinal).ToArray();
        return WriteSearchReport(files, word, reportPath);
    }

    private static int WriteSearchReport(IEnumerable<string> files, string word, string reportPath)
    {
        if (string.IsNullOrWhiteSpace(word) || word.Any(char.IsWhiteSpace))
            throw new ArgumentException("Введіть одне слово.", nameof(word));

        const string wordCharacters = @"[\p{L}\p{M}\p{N}_]";
        var expression = new Regex($"(?<!{wordCharacters}){Regex.Escape(word)}(?!{wordCharacters})",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var results = files.Select(path => (Path: path, Count: File.ReadLines(path)
            .Sum(line => expression.Count(line)))).ToArray();
        var total = results.Sum(result => result.Count);

        using var stream = new FileStream(reportPath, FileMode.CreateNew);
        using var writer = new StreamWriter(stream);
        writer.WriteLine($"Слово: {word}");
        foreach (var result in results)
            writer.WriteLine($"{result.Path} — {result.Count}");
        writer.WriteLine($"Усього входжень: {total}");
        return total;
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name is "." or ".." ||
            name.Contains('/') || name.Contains('\\') || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("Вкажіть ім’я файлу без шляху.", nameof(name));
        }
        return name;
    }

    private static EnumerationOptions ScanOptions(bool recursive) => new()
    {
        RecurseSubdirectories = recursive,
        AttributesToSkip = FileAttributes.ReparsePoint,
        IgnoreInaccessible = false
    };
}
