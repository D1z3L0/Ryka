using System;
using System.Collections.Generic;

namespace IKNine.AppData
{
    public static class DemoData
    {
        public static List<Rabota> RabotaList = new List<Rabota>
        {
            new Rabota { IDWORK = 1, prof = "Слесарь", needskill = "Работа с инструментом", workkooficent = 2, money = 30000 },
            new Rabota { IDWORK = 2, prof = "Повар", needskill = "Готовка, санитария", workkooficent = 1, money = 25000 },
            new Rabota { IDWORK = 3, prof = "Строитель", needskill = "Кирпичная кладка", workkooficent = 3, money = 35000 },
            new Rabota { IDWORK = 4, prof = "Уборщик", needskill = "Уборка помещений", workkooficent = 1, money = 20000 },
            new Rabota { IDWORK = 5, prof = "Электрик", needskill = "Работа с электрикой", workkooficent = 2, money = 32000 }
        };

        public static List<YKRF> YKRFList = new List<YKRF>
        {
            new YKRF { IDYK = 1, Stat = "Статья 1", textstat = "Кража", Heavy = "Средняя", srok = 5, udo = true, workda = true },
            new YKRF { IDYK = 2, Stat = "Статья 2", textstat = "Грабеж", Heavy = "Тяжелая", srok = 7, udo = true, workda = true },
            new YKRF { IDYK = 3, Stat = "Статья 3", textstat = "Мошенничество", Heavy = "Легкая", srok = 3, udo = false, workda = true }
        };

        public static List<Zeki> ZekiList = new List<Zeki>
        {
            new Zeki { IDPIR = 1, FIO = "Иванов Иван Иванович", Gender = "М", Birhday = new DateTime(1990, 1, 1), Heatlh = "Хорошее" },
            new Zeki { IDPIR = 2, FIO = "Петров Петр Петрович", Gender = "М", Birhday = new DateTime(1985, 5, 15), Heatlh = "Среднее" },
            new Zeki { IDPIR = 3, FIO = "Сидорова Анна Петровна", Gender = "Ж", Birhday = new DateTime(1988, 8, 20), Heatlh = "Хорошее" }
        };

        public static List<Ychet> YchetList = new List<Ychet>
        {
            new Ychet { IDYCH = 1, IDYK = 1, IDPIR = 1, UDO = true, Sroksizo = 5, Kooficent = 2 },
            new Ychet { IDYCH = 2, IDYK = 2, IDPIR = 2, UDO = true, Sroksizo = 7, Kooficent = 3 },
            new Ychet { IDYCH = 3, IDYK = 3, IDPIR = 3, UDO = false, Sroksizo = 3, Kooficent = 1 }
        };

        public static List<ZekiRabota> ZekiRabotaList = new List<ZekiRabota>
        {
            new ZekiRabota { IDRAB = 1, IDPIR = 1, IDWORK = 1, daywork = "Понедельник", hourwork = 8 },
            new ZekiRabota { IDRAB = 2, IDPIR = 2, IDWORK = 2, daywork = "Вторник", hourwork = 6 },
            new ZekiRabota { IDRAB = 3, IDPIR = 3, IDWORK = 3, daywork = "Среда", hourwork = 8 }
        };
    }
} 