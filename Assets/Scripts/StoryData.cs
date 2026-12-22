public enum Speaker
{
    Luka,
    LukaThought,
    Boss,
    AgnesCute,
    AgnesUnhinged,
    Narrator
}

public struct DialogueLine
{
    public Speaker Speaker;
    public string Ru;
    public string En;
    public bool Flicker;
    public bool ShiftToColor;

    public string Text => Loc.T(Ru, En);

    public DialogueLine(Speaker speaker, string ru, string en, bool flicker = false, bool shiftToColor = false)
    {
        Speaker = speaker;
        Ru = ru;
        En = en;
        Flicker = flicker;
        ShiftToColor = shiftToColor;
    }
}

public enum EndingType
{
    Bad,
    IllusionGood,
    Joke
}

public struct EndingData
{
    public EndingType Type;
    public string TitleRu;
    public string TitleEn;
    public DialogueLine[] RevealLines;
    public string EpilogueRu;
    public string EpilogueEn;
    public string QuoteRu;
    public string QuoteEn;
    public string QuoteAuthorRu;
    public string QuoteAuthorEn;

    public string Title => Loc.T(TitleRu, TitleEn);
    public string Epilogue => Loc.T(EpilogueRu, EpilogueEn);
    public string Quote => Loc.T(QuoteRu, QuoteEn);
    public string QuoteAuthor => Loc.T(QuoteAuthorRu, QuoteAuthorEn);
}

public static class StoryData
{
    public static string GetTimeSkipBannerText()
    {
        return Loc.T(
            "154 / 156 подарков собрано\nОстался один дом.",
            "154 / 156 gifts collected\nOne house left."
        );
    }

    public static DialogueLine[] GetIntroCallLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Boss,
                "Здравствуй, Лука! Знаю, что ты взял сегодня отгул, но у нас не хватает рук. Сокращение кадров, понимаешь? Тебе надо поехать в Коузилэнд, это недалеко от твоего дома.",
                "Hello, Luka! I know you took the day off today, but we're short-handed. Staff cuts, you understand? You have to drive out to Cozyland. It's right near your place."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Да, понимаю, босс.",
                "Yeah, I understand, boss."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Коузилэнд помнишь? Ты же там дом продал. Когда жены не стало.",
                "Remember Cozyland? You sold your house there. After your wife died."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Я в курсе, где он. Давайте по работе.",
                "I know where it is. Can we stick to the job?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Тогда по работе. До утра заберёшь все подарки. Там каждый каждого знает, так что по крышам не топай. Они и так жалуются, что по ночам кто-то скребётся.",
                "Fine. Get every gift out of town by morning. Everybody knows everybody there, so keep off the roofs. They’re already complaining about scratching noises at night."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Понял. А можно отказаться?",
                "Got it. Can I pass on this one?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Это был не вопрос, а утверждение. Ты едешь и точка.",
                "That wasn't a question. You're going. End of story."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Служба по устранению праздников. Ну хоть мой выходной вы, суки, устранили на отлично.",
                "Holiday Removal Service. Well, the bastards sure did a number on my day off.",
                false, true
            ),
            new DialogueLine(
                Speaker.Boss,
                "Аууу? Ты еще тут?",
                "Hello? Still there?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Ну да.",
                "Uh, yeah."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Выехал уже?",
                "Already on the road?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Нет, собираюсь только.",
                "No, just getting ready."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Помни, заплатим вдвойне. Как приедешь — набери, а то я волнуюсь за тебя.",
                "Remember, we're paying you double. Call me when you get there—I get worried sick about you."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Да-да, наберу.",
                "Yeah, yeah, I'll call."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Лука, и если за рулём начнёшь клевать носом — остановись. Помнишь, в прошлый раз…",
                "Luka, if you start nodding off, pull over. Remember what happened last time…"
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Помню я. Пустая дорога. Удар. Ледяная колея, наверное.",
                "I remember. Empty road. A thump. Probably a rut in the ice."
            )
        };
    }

    public static DialogueLine[] GetHouse1ArrivalLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Luka,
                "Але, босс. Я приехал, что дальше?",
                "Hey, boss. I'm here. What now?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Заходишь в первый дом, находишь вентиляцию, залезаешь туда, добираешься до комнаты с подарками и забираешь их. Спрашиваешь, будто первый день работаешь.",
                "Go into the first house, find the vent, crawl through it, reach the room with the gifts, and grab them. Asking like it's your first day on the job."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Ну и что, что не первый? Каждый раз инструкции дают — вдруг что поменялось.",
                "So what if it's not my first time? They give instructions every run—what if something changed?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Да, понял.",
                "Yeah, I got it."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Будь на связи, мало ли что случится.",
                "Stay on the line in case something happens."
            )
        };
    }

    public static DialogueLine[] GetHouse1InteriorLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Boss,
                "Ауууу? Лука?",
                "Hello? Luka?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Что?",
                "What?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Слава богу. Я думал, ты уже сдох. Зову-зову, а ты молчишь.",
                "Thank God. Thought you croaked. I kept calling and you wouldn't answer."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Видимо, в вентиляции связь не ловит. Ну и отлично, хоть секунду тишины.",
                "Guess there's no signal in the vents. Great—at least two seconds of quiet."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Я в комнате. Что дальше, босс?",
                "I'm in the room. What now, boss?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Не общайся со мной так! Бери подарок и обратно к машине через вентиляцию.",
                "Watch the tone! Grab the gift and head back to the truck through the vents."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Подумаю. Может, останусь тут, и хрен вам, а не подарки.",
                "I'll think about it. Maybe I'll stay here and you get no gifts."
            ),
            new DialogueLine(
                Speaker.Boss,
                "ЛУКА! Не шути так!",
                "LUKA! Don't joke like that!"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Ладно, ладно. Шуток не понимаете?",
                "Relax. Can't take a joke?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Мы на работе, соблюдай приличия.",
                "We're at work. Show some professionalism."
            )
        };
    }

    public static DialogueLine[] GetHouse1ExitLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Boss,
                "Как успехи с первым домом? Забрал подарочки?",
                "How was the first house? Grab the gifts?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Да, все в машине.",
                "Yeah, all done."
            ),
            new DialogueLine(
                Speaker.Boss,
                "Молодец. Не зря лучший работник месяца.",
                "Good boy. Employee of the month for a reason."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Молодец? И все? Деньги когда?",
                "Good boy? That's it? When's the money coming?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Дальше сам. Как закончишь со следующим — позвони. Цмоки-цмоки!",
                "Handle the rest yourself. Call when the next house is done. Kisses, kisses!"
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Работай в выходной... спасибо хоть за двойную оплату. Быстрее закончу — быстрее уеду.",
                "Working on a day off... at least it's double pay. Faster I finish, faster I leave."
            )
        };
    }

    public static DialogueLine[] GetHouse2ArrivalLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Опять вентиляция. Как же достало ползать по этим трубам. Последняя миссия в этом году, потом десять дней отдыха.",
                "Another vent. Hate crawling through these pipes. Last mission of the year, then ten days off."
            )
        };
    }

    public static DialogueLine[] GetHouse2InteriorLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Подарки, подарки... скоро стошнит от этого слова.",
                "One more person says ‘gifts’ and I’m gonna puke."
            )
        };
    }

    public static DialogueLine[] GetHouse2ExitLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Luka,
                "Забрал подарки. Доволен?",
                "Got the gifts. Happy now?"
            ),
            new DialogueLine(
                Speaker.Boss,
                "Уфф, ты такой душенька.",
                "Ufff, you're such a darling."
            )
        };
    }

    public static DialogueLine[] GetHouse3ArrivalLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Последний дом и заслуженный отдых.",
                "One last house, then ten days off."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Странный дом... заброшенный вроде, а огни горят. Предчувствие паршивое.",
                "Weird place... looks abandoned, yet the lights are on. Got a bad feeling."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Да плевать. Еще одна вентиляция — фу, как тут грязно.",
                "Whatever. One more vent—damn, it's filthy in here."
            )
        };
    }

    public static DialogueLine[] GetHouse3InteriorLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Да ладно. Я сам эти обои клеил. За шкафом до сих пор кусок вверх ногами.",
                "No way. I hung this wallpaper myself. That strip behind the wardrobe is still upside down."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "И запах. Имбирные пряники с молоком. Беру подарок под елкой и сваливаю.",
                "And that smell. Gingerbread and milk. Grab the gift under the tree and leave."
            )
        };
    }

    public static DialogueLine[] GetAgnesAppearLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.AgnesCute,
                "Приветик!",
                "Hi there!",
                true
            ),
            new DialogueLine(
                Speaker.Luka,
                "Привет. А почему такая миленькая девочка... эээ... еще не в кроватке?",
                "Hey. Why isn't a cute little girl like you... uh... in bed yet?"
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Я не сплю, потому что мне не нужен сон. Я пришла навестить тебя.",
                "I don't sleep because I don't need sleep. I came to visit you."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Меня?",
                "Me?"
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Что за хрень происходит? Кто она такая? Надо отправить ее спать и уходить.",
                "What the hell is happening? Who is she? Need to send her to bed and leave."
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Да, тебя. Ты так удивлен, будто не помнишь меня.",
                "Yes, you. You look surprised, like you don't remember me."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Надо соврать, тогда отстанет.",
                "Better lie, maybe she'll leave me alone."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Конечно помню. А напомни свое имя?",
                "Yeah, of course I remember you. Remind me of your name?"
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Агнес. А машинку нашу помнишь? Мы с мамой и папой ехали на Новый год к друзьям. Ты в нас врезался, дяденька. И даже не остановился.",
                "Agnes. Do you remember our little car? Mum and Dad were taking me to see friends for New Year’s. You hit us, mister. You didn’t even stop.",
                true
            ),
            new DialogueLine(
                Speaker.Luka,
                "Что ты несешь? Тебе просто приснился плохой сон.",
                "What are you talking about? You just had a bad dream."
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Дело дрянь. Она совсем поехала.",
                "This is bad. She's completely out of her mind."
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Ага, сон. А на могилке у меня тогда кто цветочки меняет, дяденька?",
                "A dream? Then who keeps leaving pretty little flowers on my grave, mister?"
            ),
            new DialogueLine(
                Speaker.Luka,
                "Агнес, ты меня с кем-то перепутала.",
                "Agnes, you've got me mixed up with someone else."
            ),
            new DialogueLine(
                Speaker.AgnesUnhinged,
                "НЕТ! Я так долго за тобой следила! Ты Лука, 35 лет, из этого города!",
                "NO! I watched you for so long! You're Luka, 35, from this town!",
                true
            ),
            new DialogueLine(
                Speaker.AgnesUnhinged,
                "Ну-ка, замри. Хочу посмотреть, как в тебе звёздочка застрянет.",
                "Hold still, sweetheart. Let’s see how deep this little star goes.",
                true
            ),
            new DialogueLine(
                Speaker.Luka,
                "Эээ, ты права! Оружие убери. Я реально не помню эту аварию, прости!",
                "Uh, you're right! Put the shuriken down. I really don't remember that crash, sorry!"
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Вот тебе и колея. Чёрт. Я ведь даже в зеркало не глянул.",
                "So much for that rut. Shit. I didn’t even check the mirror."
            ),
            new DialogueLine(
                Speaker.AgnesUnhinged,
                "Не хочешь по-хорошему? Тогда сыграем в догонялки! Я вожу, а ты беги. У тебя фора 10 секунд! АХАХАХАХА!",
                "Won't do it the easy way? Let's play tag! I'm it, you run. Ten-second head start! HAHAHAHA!",
                true
            )
        };
    }

    public static DialogueLine[] GetChaseNoSignalLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.Luka,
                "Возьми трубку! Ну давай же! Весь день доставал, а сейчас молчит!",
                "Pick up! Come on! The bastard called all day. Now he won’t pick up?"
            ),
            new DialogueLine(
                Speaker.Narrator,
                "Связи нет. Только мертвый шум в динамике.",
                "No signal. Just static."
            )
        };
    }

    public static DialogueLine[] GetHatchLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Тупик. Чёрт! Стоп… под ногами люк!",
                "Dead end. Shit! Wait… there's a hatch under my feet!"
            )
        };
    }

    public static DialogueLine[] GetBasementWakeLines()
    {
        return new[]
        {
            new DialogueLine(
                Speaker.LukaThought,
                "Что? Где я? Почему я жив? Почему я связан?",
                "What? Where am I? Why am I alive? Why am I tied up?"
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Приветик! Наконец проснулся, пупсик! Хорошо поиграли — ты так бежал, что забыл смотреть под ноги. Ха-ха!",
                "Hi there! Finally awake, sweetheart! Fun game—you ran so hard you forgot to watch your step. Haha!"
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Сегодня твою судьбу решат три подарка на столе. Выбирай один — дам подсказку про каждый!",
                "Today three gifts on the table decide your fate. Pick one—I'll give you a hint for each!"
            ),
            new DialogueLine(
                Speaker.LukaThought,
                "Охренеть. Столько коробок за ночь, а теперь от одной зависит, выйду я отсюда или нет.",
                "All those damn boxes tonight, and now one decides if I get out of here."
            ),
            new DialogueLine(
                Speaker.Luka,
                "Выбора, как понимаю, нет?",
                "Guess I don't have a choice?"
            ),
            new DialogueLine(
                Speaker.AgnesCute,
                "Ага, правильно понял, дяденька.",
                "Nope, you got it, mister."
            )
        };
    }

    public static DialogueLine[] GetCookieMemoryLines()
    {
        return new[]
        {
            new DialogueLine(Speaker.AgnesCute,
                "Все шесть нашёл! Мама такие пекла. А рецепт был на обороте моей первой фотографии. Вот этой.",
                "You found all six! Mum used to bake these. The recipe was on the back of my very first photo. This one."),
            new DialogueLine(Speaker.LukaThought,
                "Мой почерк. Я сам отдал этот снимок тем людям. Вместе с кроваткой.",
                "My handwriting. I gave that photo to the couple who adopted her. Along with the crib."),
            new DialogueLine(Speaker.Luka,
                "Когда твоя мама умерла, я решил, что тебе без меня будет лучше. Господи, Агнес. Это же я тебя отдал.",
                "When your mother died, I thought you’d be better off without me. God, Agnes. I’m the one who gave you up."),
            new DialogueLine(Speaker.AgnesCute,
                "Папа?.. А я всё думала, зачем ты тогда купил мне мишку, если сам ушёл.",
                "Dad? I always wondered why you bought me that little bear if you were going to leave."),
            new DialogueLine(Speaker.AgnesCute,
                "Теперь твоя очередь выбирать. Только не закрывай глазки, ладно?",
                "Your turn to choose now. Keep your eyes open this time, okay?")
        };
    }

    public static string GetGiftHint(EndingType type)
    {
        switch (type)
        {
            case EndingType.Bad:
                return Loc.T(
                    "«Видишь, как блестит, дяденька? Я им ленточки режу. Ой, пальчик прячь.»",
                    "\"See it sparkle, mister? I use it for cutting ribbons. Oops. Mind that little finger.\""
                );
            case EndingType.IllusionGood:
                return Loc.T(
                    "«У него ушко оторвано. Я пришила. Зато теперь он все мои секретики слышит.»",
                    "\"His little ear came off. I sewed it back on. Now he can hear all my secrets.\""
                );
            case EndingType.Joke:
                return Loc.T(
                    "«Одним пальчиком — и во всём Коузилэнде сразу станет светло. Только глазки закрой.»",
                    "\"Just one little tap and all of Cozyland lights up. Close your eyes first.\""
                );
            default:
                return "";
        }
    }

    public static EndingData GetEndingData(EndingType type)
    {
        switch (type)
        {
            case EndingType.Bad:
                return new EndingData
                {
                    Type = EndingType.Bad,
                    TitleRu = "Плохая концовка",
                    TitleEn = "Bad Ending",
                    RevealLines = new[]
                    {
                        new DialogueLine(
                            Speaker.AgnesCute,
                            "Ой. Ты не должен был этого увидеть. Прости, дяденька. Сейчас все исправим.",
                            "Oh. You weren't supposed to see that. Sorry, mister. We'll fix it right now."
                        ),
                        new DialogueLine(
                            Speaker.Luka,
                            "И что это значит?",
                            "And what's that supposed to mean?"
                        ),
                        new DialogueLine(
                            Speaker.AgnesUnhinged,
                            "Это значит, что ты не выберешься отсюда живым. Прощай, мой прекрасный дядя!",
                            "It means you're not leaving here alive. Goodbye, my wonderful mister!",
                            true
                        )
                    },
                    EpilogueRu = "Лука умер в подвале. Агнес наконец перестала улыбаться.",
                    EpilogueEn = "Luka died in the basement. Agnes finally stopped smiling.",
                    QuoteRu = "Око за око — и весь мир ослепнет.",
                    QuoteEn = "An eye for an eye only ends up making the whole world blind.",
                    QuoteAuthorRu = "Махатма Ганди",
                    QuoteAuthorEn = "Mahatma Gandhi"
                };

            case EndingType.IllusionGood:
                return new EndingData
                {
                    Type = EndingType.IllusionGood,
                    TitleRu = "Иллюзия хорошей концовки",
                    TitleEn = "Illusion of a Good Ending",
                    RevealLines = new[]
                    {
                        new DialogueLine(
                            Speaker.AgnesCute,
                            "Ух ты. Мой мишка… Ладно, дяденька, иди домой. Мишку только оставь, хорошо?",
                            "Oh. My little bear… All right, mister. You can go home. Just leave him here, okay?"
                        ),
                        new DialogueLine(
                            Speaker.Narrator,
                            "Она щелкает пальцами, веревки падают. Лука выходит на улицу и открывает дверцу машины.",
                            "She snaps her fingers and the ropes fall away. Luka walks outside and opens the truck door."
                        ),
                        new DialogueLine(
                            Speaker.Narrator,
                            "На водительском сиденье — мокрый след маленькой ладони.",
                            "There’s a small, wet handprint on the driver’s seat."
                        )
                    },
                    EpilogueRu = "Вы умерли сразу после того, как сели в машину. Вас похоронили на кладбище в Коузилэнде.",
                    EpilogueEn = "You died the moment you got into the truck. You were buried in the Cozyland cemetery.",
                    QuoteRu = "Всё, что видим мы иль чем кажемся, — лишь сон во сне.",
                    QuoteEn = "All that we see or seem is but a dream within a dream.",
                    QuoteAuthorRu = "Эдгар Аллан По",
                    QuoteAuthorEn = "Edgar Allan Poe"
                };

            default:
                return new EndingData
                {
                    Type = EndingType.Joke,
                    TitleRu = "Рофельная концовка",
                    TitleEn = "Joke Ending",
                    RevealLines = new[]
                    {
                        new DialogueLine(
                            Speaker.AgnesCute,
                            "О, кнопочка! Не помню, от чего она. Ну-ка нажму сама — проверим!",
                            "Oh, a little button! Forgot what it's for. Let me press it myself and find out!"
                        ),
                        new DialogueLine(
                            Speaker.Narrator,
                            "Агнес с улыбкой жмет красную кнопку. Вдалеке Коузилэнд исчезает во вспышке.",
                            "Agnes smiles and slams the red button herself. Miles away, Cozyland vanishes in a blinding flash."
                        )
                    },
                    EpilogueRu = "Коузилэнд уничтожен. Зато план по подаркам наконец-то закрыт.",
                    EpilogueEn = "Cozyland is gone. At least the quota is finally zero.",
                    QuoteRu = "Теперь я стал Смертью, разрушителем миров.",
                    QuoteEn = "Now I am become Death, the destroyer of worlds.",
                    QuoteAuthorRu = "Роберт Оппенгеймер",
                    QuoteAuthorEn = "J. Robert Oppenheimer"
                };
        }
    }
}
