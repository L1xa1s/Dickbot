namespace DickBot.Core;

public static class Text
{
    public static string START_TEXT { get; } =
        "Привет! Я бот по увеличению писюна\n\n" +
        $"Смысл бота: бот работает только в чатах. Раз в {TimeInterval.HOURS}" +
        " часа игрок может прописать команду /dick, где в ответ получит от бота рандомное число.\n" +
        $"Рандом работает от {RangeDick.MIN} см до {RangeDick.MAX} см.";
    public static string ERROR_TEXT_COMMAND_AVAILABLE_PRIVATE_MESSAGES { get; } = "Эта команда доступна лишь в личке с ботом!";
}