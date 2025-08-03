namespace DickBot.Core;

public static class Text
{
    public static readonly string START_TEXT =
        $"Привет! Я бот по увеличению писюна\n\n" +
        $"Смысл бота: бот работает только в чатах. Раз в {TimeInterval.HOURS}" +
        $" часа игрок может прописать команду /dick, где в ответ получит от бота рандомное число.\n" +
        $"Рандом работает от {Range.MIN} см до {Range.MAX} см.";
}