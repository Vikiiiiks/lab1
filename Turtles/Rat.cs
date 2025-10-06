using System;
using System.Collections.Generic;
using System.Linq;

namespace Turtles
{
    public class Rat : MutatedAnimal, ICanTeach, ICanMeditate
    {
        public Rat(string name) : base(name, "крыса", "наставник", "спокойный")
        {
            Skills = new Dictionary<string, int>
            {
                { "катана", 10 },
                { "сай", 10 },
                { "бо", 10 },
                { "нунчаки", 10 }
            };
            MainSkill = "все";
        }

        public void Teach(MutatedAnimal student, string skill)
        {
            if (Skills.ContainsKey(skill))
            {
                if (student.Skills.ContainsKey(skill))
                {
                    if (student.Skills[skill] < 10)
                    {
                        student.Skills[skill]++;
                        Console.WriteLine($"{Name} учил {student.Name}. {skill} уровень сейчас {student.Skills[skill]}.");
                    }
                    else
                    {
                        Console.WriteLine($"{student.Name} уже является мастером {skill}.");
                    }
                }
                else
                {
                    student.Skills[skill] = 1;
                    Console.WriteLine($"{Name} учил {student.Name} новый навык: {skill} (уровень 1).");
                }
            }
            else
            {
                Console.WriteLine($"{Name} не владеет этим навыком: {skill}.");
            }
        }

        public void Meditate()
        {
            ChangeMood("спокойный");
            Console.WriteLine($"{Name} медитирует и восстанавливает внутреннее равновесие.");
        }

        public void GiveAdvice(MutatedAnimal student)
        {
            Console.WriteLine($"{Name} дает советы {student.Name}...");
            switch (Mood)
            {
                case "спокойный":
                    var anySkill = student.Skills.Keys.FirstOrDefault();
                    if (!string.IsNullOrEmpty(anySkill) && student.Skills[anySkill] < 10)
                    {
                        student.Skills[anySkill]++;
                        Console.WriteLine($"Мудрый совет! {student.Name} {anySkill} увеличен до {student.Skills[anySkill]}.");
                    }
                    break;
                case "строгий":
                    student.ChangeMood("спокойный");
                    Console.WriteLine($"{student.Name} взяли себя в руки.");
                    break;
                case "усталость":
                    Console.WriteLine("Сплинтер слишком устал — совет не возымел действия.");
                    break;
            }
        }

        public override void ReactTo(MutatedAnimal other)
        {
            Console.WriteLine($"{Name} спокойно кивает на {other.Name}.");
        }
    }
}
