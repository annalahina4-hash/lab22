using System.Collections.Generic;

//Основная часть — «Анализатор слов»
HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Введите слово для добавления в исключения: ");
string addExclusion = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Add(addExclusion))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}

// 3. Удаление исключения
Console.Write("Введите слово для удаления из исключений: ");
string removeExclusion = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Remove(removeExclusion))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}

Console.WriteLine($"Количество исключений: {excludedWords.Count}");


Console.WriteLine();
Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);


Dictionary<string, int> frequencies = new Dictionary<string, int>();

for (int i = 0; i < words.Length; i++)
{
    if (!excludedWords.Contains(words[i]))
    {
        AddWord(frequencies, words[i]);
    }
}


int totalWords = words.Length;
int countedWords = SumFrequencies(frequencies);
int skippedWords = totalWords - countedWords;

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {totalWords}");
Console.WriteLine($"Пропущено слов: {skippedWords}");
Console.WriteLine($"Учтено слов: {countedWords}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);

Console.WriteLine();
Console.Write("Введите слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (frequencies.TryGetValue(searchWord, out int foundCount))
{
    Console.WriteLine($"Количество вхождений: {foundCount}");
}
else
{
    Console.WriteLine("Слово не найдено");
}



void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;
    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }
    return sum;
}

void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}
//Найдите ошибку: повторяющийся ключ
// Dictionary<string, int> repeated = new Dictionary<string, int>();
// repeated.Add("код", 1);
// repeated["код"] = 2;

// Console.WriteLine(repeated["код"]); 
// Console.WriteLine(repeated.Count);  

//Найдите ошибку: отсутствующий ключ
// Dictionary<string, int> checkedWords = new Dictionary<string, int>
// {
//     { "код", 2 }
// };

// if (checkedWords.TryGetValue("план", out int count))
//     Console.WriteLine($"Найдено: {count}");
// else
//     Console.WriteLine("Слово не найдено");

// if (checkedWords.TryGetValue("код", out count))
//     Console.WriteLine($"Найдено: {count}");

//Найдите ошибку: количество слов и уникальных слов
// string[] words = { "код", "код", "тест" };
// HashSet<string> unique = new HashSet<string>(words);

// Console.WriteLine($"Всего слов: {words.Length}");
// Console.WriteLine($"Разных слов: {unique.Count}");

//Найдите ошибку: частота не увеличивается
// Dictionary<string, int> frequencies = new Dictionary<string, int>();

// AddWord(frequencies, "код");
// AddWord(frequencies, "код");

// Console.WriteLine(frequencies["код"]);

// void AddWord(Dictionary<string, int> frequencies, string word)
// {
//     if (frequencies.TryGetValue(word, out int count))
//         frequencies[word] = count + 1;
//     else
//         frequencies.Add(word, 1);
// }

//Самостоятельное задание(вариант 2)
// Console.Write("Введите первую строку: ");
// string text = Console.ReadLine() ?? "";

// Console.Write("Введите вторую строку: ");
// string secondText = Console.ReadLine() ?? "";

// HashSet<string> commonWords = FindCommonWords(text, secondText);

// if (commonWords.Count == 0)
// {
//     Console.WriteLine("Общих слов нет");
// }
// else
// {
//     Console.WriteLine($"Количество общих слов: {commonWords.Count}");
//     Console.WriteLine("Общие слова:");
//     foreach (string word in commonWords)
//     {
//         Console.WriteLine(word);
//     }
// }

// HashSet<string> FindCommonWords(string firstText, string secondText)
// {
//     HashSet<string> firstSet = new HashSet<string>(
//         firstText.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)
//     );

//     HashSet<string> secondSet = new HashSet<string>(
//         secondText.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries)
//     );

//     firstSet.IntersectWith(secondSet);
//     return firstSet;
// }
