using System.Reflection;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var areas = LoadClass("Geometry", "Areas");
var text = LoadClass("TextTools", "TextOperations");
var contacts = LoadClass("Contacts", "ContactValidator");
var files = LoadClass("FileTools", "FileOperations");

Check("Площа квадрата", 25.0, Call<double>(areas, "Square", 5.0));
Check("Площа прямокутника", 24.0, Call<double>(areas, "Rectangle", 4.0, 6.0));
Check("Площа трикутника", 12.0, Call<double>(areas, "Triangle", 4.0, 6.0));

Check("Паліндром", true, Call<bool>(text, "IsPalindrome", "Я несу гусеня"));
Check("Звичайний рядок", false, Call<bool>(text, "IsPalindrome", "Привіт"));
Check("Кількість речень", 3, Call<int>(text, "CountSentences", "Привіт! Як справи? Добре..."));
Check("Перевернутий рядок", "аваК", Call<string>(text, "Reverse", "Кава"));

CheckContact("ПІБ", "IsName", "Олена Олегівна Коваль", "Коваль7");
CheckContact("Вік", "IsAge", "25", "25 років");
CheckContact("Телефон", "IsPhone", "+380671234567", "067123456");
CheckContact("Email", "IsEmail", "olena@example.com", "olena@example");

var workspace = Directory.CreateTempSubdirectory("DynamicLibraries-").FullName;
var source = Path.Combine(workspace, "source");
var nested = Directory.CreateDirectory(Path.Combine(source, "nested")).FullName;
var sourceFile = Path.Combine(source, "text.txt");
File.WriteAllText(sourceFile, "Кіт і кіт. Кітеня.");
File.WriteAllText(Path.Combine(nested, "more.txt"), "Тут є КІТ.");

var copy = Path.Combine(workspace, "copy.txt");
Invoke(files, "CopyFile", sourceFile, copy);
Check("Копіювання файлу", File.ReadAllText(sourceFile), File.ReadAllText(copy));

var directoryCopy = Path.Combine(workspace, "directory-copy");
Invoke(files, "CopyDirectory", source, directoryCopy);
Check("Копіювання підпапки", true, File.Exists(Path.Combine(directoryCopy, "nested", "more.txt")));

var moved = Path.Combine(workspace, "moved.txt");
Invoke(files, "MoveFile", copy, moved);
Check("Перенесення файлу", true, File.Exists(moved) && !File.Exists(copy));
Invoke(files, "DeleteFile", workspace, "moved.txt");
Check("Видалення за іменем", false, File.Exists(moved));

File.WriteAllText(Path.Combine(workspace, "first.tmp"), "");
File.WriteAllText(Path.Combine(workspace, "second.tmp"), "");
Invoke(files, "DeleteFiles", workspace, new[] { "first.tmp", "second.tmp" });
Check("Видалення за набором імен", 0, Directory.GetFiles(workspace, "*.tmp").Length);
File.WriteAllText(Path.Combine(workspace, "mask.tmp"), "");
Check("Видалення за маскою", 1, Call<int>(files, "DeleteByMask", workspace, "*.tmp"));
Check("Файли після видалення за маскою", 0, Directory.GetFiles(workspace, "*.tmp").Length);

var fileReport = Path.Combine(workspace, "file-report.txt");
var directoryReport = Path.Combine(workspace, "directory-report.txt");
Check("Входження у файлі", 2, Call<int>(files, "SearchFile", sourceFile, "кіт", fileReport));
Check("Входження в папці", 3, Call<int>(files, "SearchDirectory", source, "кіт", directoryReport));
Check("Звіт за файлом", true, File.ReadAllText(fileReport).Contains("Усього входжень: 2"));
Check("Звіт за папкою", true, File.ReadAllText(directoryReport).Contains("Усього входжень: 3"));

Console.WriteLine($"Звіт за файлом: {fileReport}");
Console.WriteLine($"Звіт за папкою: {directoryReport}");

void CheckContact(string title, string method, string valid, string invalid)
{
    Check($"{title} — правильне значення", true, Call<bool>(contacts, method, valid));
    Check($"{title} — помилкове значення", false, Call<bool>(contacts, method, invalid));
}

static Type LoadClass(string assembly, string className)
{
    var path = Path.Combine(AppContext.BaseDirectory, "Libraries", assembly + ".dll");
    return Assembly.LoadFrom(path).GetType($"{assembly}.{className}", throwOnError: true)!;
}

static object? Invoke(Type type, string method, params object[] arguments)
{
    return type.GetMethod(method)!.Invoke(null, arguments);
}

static T Call<T>(Type type, string method, params object[] arguments)
{
    return (T)Invoke(type, method, arguments)!;
}

static void Check<T>(string title, T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new InvalidOperationException($"{title}: очікувалося {expected}, отримано {actual}.");
    Console.WriteLine($"{title}: {actual}");
}
