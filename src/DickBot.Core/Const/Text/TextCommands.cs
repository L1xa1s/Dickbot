namespace DickBot.Core;

public static class TextCommands
{
    public static string START_COMMAND_TEXT { get; } =
        "Привет! Я бот по увеличению писюна\n\n" +
        $"Смысл бота: бот работает только в чатах. Раз в {TimeInterval.HOURS}" +
        " часа игрок может прописать команду /dick, где в ответ получит от бота рандомное число.\n" +
        $"Рандом работает от {RangeDick.MIN} см до {RangeDick.MAX} см.";
}
