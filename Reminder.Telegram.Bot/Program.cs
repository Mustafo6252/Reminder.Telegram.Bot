using Reminder.Telegram.Bot.Models;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;


internal class Program
{
    private static Dictionary<long, int> stepTracker;
    private static Dictionary<long, Homework> tempHomeworks;
    private static Dictionary<int, Homework> Homeworks;
    private static Homework homework;
    const string telegramBotToken = "8290973350:AAHxKm1sIYdTGXR4bnL8xIYzGOCpgT8aLFw";
    private static TelegramBotClient telegramBot;

    private static void Main(string[] args)
    {
        stepTracker = new Dictionary<long, int>();
        tempHomeworks = new Dictionary<long, Homework>();
        Homeworks = new Dictionary<int, Homework>();
        homework = new Homework();
        telegramBot = new TelegramBotClient(telegramBotToken);

        var receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = Array.Empty<UpdateType>()
        };

        telegramBot.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandleErrorAsync,
            receiverOptions: receiverOptions);

        Console.ReadKey();
    }

    static async Task HandleUpdateAsync(ITelegramBotClient telegramBotClient, Update update, CancellationToken ct)
    {
        switch (update.Type)
        {
            case UpdateType.Message:
                await HandleMessageAsync(telegramBotClient, update.Message, ct);
                break;

            case UpdateType.CallbackQuery:
                await HandleCallbackQueryAsync(telegramBotClient, update.CallbackQuery);
                break;
        }
    }

    static async Task HandleMessageAsync(ITelegramBotClient telegramBotClient, Message message, CancellationToken ct)
    {
        string text = message.Text;
        long chatId = message.Chat.Id;
        int number = 0;

        if (text == "/start")
        {
            await telegramBotClient.SendMessage(
                chatId,
                "Welcome to Telegram Bot For Homeworks");
        }

        else if (text == "/profile")
        {
            var user = message.From;
            string profile = $"""
                              Name:{user.FirstName},
                              Username:{user.Username},
                              The number of Homeworks:{Homeworks.Count}
                              """;
            await telegramBotClient.SendMessage(
                chatId, profile);
        }

        else if (text == "/addhw")
        {
            tempHomeworks[chatId] = new Homework();
            stepTracker[chatId] = 1;
            await telegramBotClient.SendMessage(chatId, "📚 Enter homework subject:");
        }
        else if (stepTracker.TryGetValue(chatId, out int step))
        {
            if (step == 1)
            {
                tempHomeworks[chatId].Subject = text;
                stepTracker[chatId] = 2;
                await telegramBotClient.SendMessage(chatId, "✏️ Enter homework title:");
            }
            else if (step == 2)
            {
                tempHomeworks[chatId].Title = text;
                stepTracker[chatId] = 3;
                await telegramBotClient.SendMessage(chatId, "📅 Enter homework due date:");
            }
            else if (step == 3)
            {
                if (DateTime.TryParse(text, out DateTime dueDate))
                {
                    tempHomeworks[chatId].DueDate = dueDate;

                    int newId = Homeworks.Count + 1;
                    Homeworks[newId] = tempHomeworks[chatId];

                    await telegramBotClient.SendMessage(chatId,
                        $" Homework saved!\n" +
                        $"Subject: {tempHomeworks[chatId].Subject}\n" +
                        $"Title: {tempHomeworks[chatId].Title}\n" +
                        $"Due date: {tempHomeworks[chatId].DueDate:yyyy-MM-dd}");

                    stepTracker.Remove(chatId);
                    tempHomeworks.Remove(chatId);
                }
                else
                {
                    await telegramBotClient.SendMessage(chatId,
                        " Invalid date format! Please enter in yyyy-MM-dd format:");
                }
            }
        }

        else if (text == "/myhw")
        {
            if (Homeworks.Count == 0)
            {
                await telegramBotClient.SendMessage(chatId, "Homeworks are empty!");
            }
            else
            {
                foreach (var homework in Homeworks)
                {
                    int id;
                    id = homework.Key;
                    Homework hw = homework.Value;

                    string message1 = $"""
                                       Id: {id},
                                       Subject: {hw.Subject},
                                       Title: {hw.Title},
                                       DueDate: {hw.DueDate:yyyy-MM-dd},
                                       """;
                    await telegramBotClient.SendMessage(chatId, message1);
                }
            }
        }
        else if (text == $"/done<{number}>")
        {
            if (!Homeworks.ContainsKey(number))
            {
                await telegramBotClient.SendMessage(chatId, $"homework with {number} not found!");
            }
            else
            {
                Homeworks.Remove(number);
            }

        }
        else if (text == "/schedule")
        {
            await telegramBotClient.SendMessage(
                chatId,
                "Quyidagini birini tanlang",
                replyMarkup: new InlineKeyboardButton[]
                {
                    new InlineKeyboardButton("Monday"),
                    new InlineKeyboardButton("Tuesday"),
                    new InlineKeyboardButton("Wednesday"),
                    new InlineKeyboardButton("Thursday"),
                    new InlineKeyboardButton("Friday"),
                    new InlineKeyboardButton("Saturday"),
                });
        }

        else if (text == "/help")
        {
            var messages = await telegramBot.SendMessage(chatId,
                """
                        /start  -  salomlashish uchun,
                        /profile  - bu qancha homework borligi va profile egasi haqida ma'lumot beradi,
                        /addhw  -  homework qo'shib qo'yish uchun,
                        /myhw  -  barcha homeworklaringizni ko'rsatadi,
                        /done<0>  -  bajarib bo'lgan homeworkingizni kiritasiz va bu uni o'chiradi,
                        /schedule  -  bu haftalik kun jadvalini ko'rsatadi,
                        /help  - bu sizga yordam beradi buyruqlarni tanishtirish uchun.
                        
                """);
        }
    }

    static async Task HandleCallbackQueryAsync(ITelegramBotClient telegramBotClient, CallbackQuery callbackQuery)
    {
        long chatId = callbackQuery.From.Id;

        if (callbackQuery.Data == "Monday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Matematika, Biologiya, Fizika 
                
                """);
        }

        else if (callbackQuery.Data == "Tuesday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Matematika, Geografiya, Tarix
                """);
        }

        else if (callbackQuery.Data == "Wednesday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Fizika, Informatika, Ingliz tili
                """);
        }

        else if (callbackQuery.Data == "Thursday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Biologiya, Rus tili, Jismoniy Tarbiya
                """);
        }

        else if (callbackQuery.Data == "Friday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Tarix, Matematika, Ingliz tili
                """);
        }

        else if (callbackQuery.Data == "Saturday")
        {
            await telegramBotClient.SendMessage(
                chatId,
                """
                Fizika, Rus tili, Jismoniy Tarbiya
                """);
        }
        else if (callbackQuery.Data == "Sunday")
        {
            await telegramBotClient.SendMessage(
                chatId, "Bu kun dar mavjud emas !!!  Mazza qilib dam ol");
        }
    }
    static async Task HandleErrorAsync(ITelegramBotClient telegramBotClient, Exception exception,
        CancellationToken ct)
    {
        Console.WriteLine(exception);
    }
}