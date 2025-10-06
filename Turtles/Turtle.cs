using System;
using System.Collections.Generic;

namespace Turtles
{
    public class Turtle : MutatedAnimal, ICanInteractWithTeam
    {
        public Turtle(string name, string personality) : base(name, "черепаха", personality, "спокойное")
        {
            switch (personality)
            {
                case "лидер":
                    MainSkill = "катана";
                    break;
                case "бунтарь":
                    MainSkill = "сай";
                    break;
                case "интеллектуал":
                    MainSkill = "бо";
                    break;
                case "шутник":
                    MainSkill = "нунчаки";
                    break;
                default:
                    MainSkill = "неизвестно";
                    break;
            }

            Skills[MainSkill] = 5;
        }

        public void ApplyTeamInteraction(MutatedAnimal target, string command)
        {
            Console.WriteLine($"{Name} применяет командное взаимодействие к {target.Name}...");

            switch (Personality)
            {
                case "лидер":
                    if (target.Mood == "сердитый" || target.Mood == "нервный")
                    {
                        target.ChangeMood("спокойное");
                        Console.WriteLine($"{Name} успокаивает {target.Name}.");
                    }
                    else
                    {
                        Console.WriteLine($"{Name} наблюдает за командой — всё под контролем.");
                    }
                    break;

                case "бунтарь":
                    Train();
                    target.ChangeMood("сердитый");
                    Console.WriteLine($"{Name} затевает драку! {target.Name} теперь зол.");
                    break;

                case "интеллектуал":
                    if (target.Skills.ContainsKey(target.MainSkill))
                    {
                        target.Skills[target.MainSkill] += 2;
                        if (target.Skills[target.MainSkill] > 10) target.Skills[target.MainSkill] = 10;
                        Console.WriteLine($"{Name} улучшает {target.MainSkill} для {target.Name} с помощью гаджета! Теперь {target.Skills[target.MainSkill]}.");
                    }
                    break;

                case "шутник":
                    if (target.Personality != "бунтарь" || target.Mood != "сердитый")
                    {
                        target.ChangeMood("счастливый");
                        Console.WriteLine($"{Name} рассказывает шутку — {target.Name} смеётся!");
                    }
                    else
                    {
                        target.ChangeMood("еще злее");
                        Console.WriteLine($"{target.Name} не оценил шутку и стал ещё злее!");
                    }
                    break;
            }
        }

        public override void ReactTo(MutatedAnimal other)
        {
            string reaction = "";
            switch (Mood)
            {
                case "счастливый":
                    reaction = "смеётся и машет";
                    break;
                case "сердитый":
                    reaction = "ворчит и отворачивается";
                    break;
                case "спокойный":
                    reaction = "уважительно кивает";
                    break;
                default:
                    reaction = "смотрит с интересом";
                    break;
            }
            Console.WriteLine($"{Name} {reaction}, увидев {other.Name}.");
        }
    }
}
