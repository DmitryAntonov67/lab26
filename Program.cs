using System.Collections.Generic;
using System.IO;
using System.Text;

//Найдите ошибку: история потерялась
// string historyExamplePath = Path.Combine("data", "history-example.txt");
// Directory.CreateDirectory("data");

// File.WriteAllText(historyExamplePath, "Запись 1" + Environment.NewLine, Encoding.UTF8);
// File.AppendAllText(historyExamplePath, "Запись 2" + Environment.NewLine, Encoding.UTF8);

// Console.Write(File.ReadAllText(historyExamplePath, Encoding.UTF8));

//Найдите ошибку: одна плохая строка остановила обработку
// string[] testLines = { "80", "abc", "101", "90", "", "70", "2147483648" };
// List<int> parsedScores = ParseScores(testLines);

// Console.WriteLine($"Принято: {parsedScores.Count}");
// Console.WriteLine($"Пропущено: {testLines.Length - parsedScores.Count}");

// foreach (int score in parsedScores)
// {
//     Console.WriteLine(score);
// }

// List<int> ParseScores(string[] lines)
// {
//     List<int> scores = new List<int>();

//     foreach (string line in lines)
//     {
//         if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
//         {
//             scores.Add(score);
//         }
//     }

//     return scores;
// }
//основная часть

string dataDirectory = "data";
string inputPath = Path.Combine(dataDirectory, "scores.txt");
string reportPath = Path.Combine(dataDirectory, "report.txt");
string historyPath = Path.Combine(dataDirectory, "history.txt");
string backupPath = Path.Combine(dataDirectory, "scores-backup.txt");

try
{
    Directory.CreateDirectory(dataDirectory);
    Console.WriteLine($"Входной файл: {Path.GetFullPath(inputPath)}");

    if (!File.Exists(inputPath))
    {
        Console.WriteLine("Входной файл не найден или недоступен");
        return;
    }

    string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
// самостоятельное задание (вариант 2)
    CopyInputFile(inputPath, backupPath);

    List<int> scores = ParseScores(lines);
    int skipped = lines.Length - scores.Count;
    List<string> report = BuildReport(scores, skipped);

    File.WriteAllLines(reportPath, report, Encoding.UTF8);

    string historyEntry = $"Сохранено: {scores.Count}; пропущено: {skipped}; сумма: {SumScores(scores)}";
    File.AppendAllText(historyPath, historyEntry + Environment.NewLine, Encoding.UTF8);

    Console.WriteLine(">>> Отчёт по файлу <<<");

    foreach (string line in report)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine($"Отчёт сохранён: {Path.GetFullPath(reportPath)}");
    Console.WriteLine($"История дополнена: {Path.GetFullPath(historyPath)}");
    Console.WriteLine($"Резервная копия создана: {Path.GetFullPath(backupPath)}");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл для чтения не найден");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

List<int> ParseScores(string[] lines)
{
    List<int> scores = new List<int>();

    foreach (string line in lines)
    {
        if (int.TryParse(line, out int score) && score >= 0 && score <= 100)
        {
            scores.Add(score);
        }
    }

    return scores;
}

int SumScores(List<int> scores)
{
    int sum = 0;

    foreach (int score in scores)
    {
        sum += score;
    }

    return sum;
}

List<string> BuildReport(List<int> scores, int skipped)
{
    List<string> report = new List<string>();
    int sum = SumScores(scores);

    report.Add($"Сохранено результатов: {scores.Count}");
    report.Add($"Пропущено строк: {skipped}");
    report.Add($"Сумма: {sum}");

    if (scores.Count == 0)
    {
        report.Add("Среднее не вычисляется: список пуст");
    }
    else
    {
        double average = (double)sum / scores.Count;
        report.Add($"Среднее: {average}");
    }

    report.Add("Результаты:");

    if (scores.Count == 0)
    {
        report.Add("Список пуст");
    }
    else
    {
        foreach (int score in scores)
        {
            report.Add(score.ToString());
        }
    }

    return report;
}
// cамостоятельное задание (вариант 2)
void CopyInputFile(string sourcePath, string backupPath)
{
    File.Copy(sourcePath, backupPath, true);
}
