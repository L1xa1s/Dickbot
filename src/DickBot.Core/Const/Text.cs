namespace DickBot.Core;

public static class Text
{
    public static string START_TEXT { get; } =
        "Привет! Я бот по увеличению писюна\n\n" +
        $"Смысл бота: бот работает только в чатах. Раз в {TimeInterval.HOURS}" +
        " часа игрок может прописать команду /dick, где в ответ получит от бота рандомное число.\n" +
        $"Рандом работает от {RangeDick.MIN} см до {RangeDick.MAX} см.";
    public const string ERROR_TEXT_COMMAND_AVAILABLE_PRIVATE_MESSAGES = "Эта команда доступна лишь в личке с ботом!";
    public const string YOU_ALREADY_PLAYED = ", ты уже играл.";
    public const string DICK_SIZE_NOW = "Сейчас твой писюн равен ";
    public const string MEASUREMENT_SYSTEM = "см";
    public const string NEXT_ATTEMPT = "Следующая попытка будет доступна завтра.";
}