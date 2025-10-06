using System;
using System.Collections.Generic;

namespace Turtles
{
    public abstract class MutatedAnimal
    {
        public string Name { get; set; }
        public string AnimalType { get; private set; }
        public string Personality { get; set; }
        public string Mood { get; set; }
        public Dictionary<string, int> Skills { get; set; }
        public string MainSkill { get; protected set; }

        protected MutatedAnimal(string name, string animalType, string personality, string mood)
        {
            Name = name;
            AnimalType = animalType;
            Personality = personality;
            Mood = mood;
            Skills = new Dictionary<string, int>();
        }

        public virtual void Train()
        {
            if (Skills.ContainsKey(MainSkill) && Skills[MainSkill] < 10)
            {
                Skills[MainSkill]++;
                Console.WriteLine($"{Name} тренировка. {MainSkill} уровень сейчас {Skills[MainSkill]}.");
            }
            else
            {
                Console.WriteLine($"{Name} исчерпал все возможности {MainSkill}.");
            }
        }

        public void ChangeMood(string newMood)
        {
            Mood = newMood;
            Console.WriteLine($"{Name} сейчас {Mood}.");
        }

        public abstract void ReactTo(MutatedAnimal other);

        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Name}");
            Console.WriteLine($"Тип: {AnimalType}");
            Console.WriteLine($"Характер: {Personality}");
            Console.WriteLine($"Настроиение: {Mood}");
            Console.WriteLine("Навыки:");
            foreach (var skill in Skills)
            {
                Console.WriteLine($"  {skill.Key}: {skill.Value}");
            }
            Console.WriteLine($"Основной навык: {MainSkill}");
            Console.WriteLine();
        }

        // Добавлено для соответствия требованиям
        public override bool Equals(object? obj)
        {
            return obj is MutatedAnimal other && Name == other.Name && AnimalType == other.AnimalType;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Name, AnimalType);
        }
    }
}
