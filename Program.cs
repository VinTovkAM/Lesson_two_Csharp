string[] fruits = { "яблоко", "банан", "груша", "вишня", "персик", "слива", "ананас", "арбуз", "дыня", "лимон" };
Console.WriteLine("Добро пожаловать в игру 'Мемори'!\nВам нужно запомнить слова, которые появятся на экране, и потом ввести их в правильном порядке.");
Console.WriteLine("Сколько вам нужно слов(1-10): ");
int count_words;

while (!int.TryParse(Console.ReadLine(), out count_words) || count_words < 1 || count_words > 10)
{
    Console.WriteLine("Ошибка! Введите число от 1 до 10:");
}
Random random = new Random();

for (int i = fruits.Length - 1; i > 0; i--)
{
    int j = random.Next(i + 1);
    string temp = fruits[i];
    fruits[i] = fruits[j];
    fruits[j] = temp;
}

string[] words_remember = new string[count_words];
Array.Copy(fruits, words_remember, count_words);
Console.WriteLine("Приготовтесь! Слова появятся на экране через 3 секунды...");
Thread.Sleep(3000);
Console.WriteLine("Запомните слова: ");

foreach (string word in words_remember)
{
    Console.WriteLine(word);
    Thread.Sleep(2000);
}

Console.Clear();
Console.WriteLine("Теперь напишите слова в том порядке, в котором они были показаны.");
string[] player_words = new string[count_words];
int right_word = 0;
for (int i = 0; i < words_remember.Length; i++)
{
    Console.Write($"Слово {i + 1}: ");
    player_words[i] = Console.ReadLine();

    if (player_words[i] == words_remember[i])
    {
        right_word++;
    }

}
Console.WriteLine($"Вы правильно вспомнили {right_word} из {words_remember.Length} слов");

int score = right_word * 10;
int max_score = words_remember.Length * 10;
Console.WriteLine($"Ваш счёт: {score} очков.");

if (score == max_score)
{
    Console.WriteLine("Идеальный результат!");
}
else if (score == 0)
{
    Console.WriteLine("Попробуйте снова.");
}
else
{
    Console.WriteLine("Неплохо, но можно лучше. Попробуйте снова.");
}