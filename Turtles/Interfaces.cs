using System;

namespace Turtles
{
    public interface ICanTeach
    {
        void Teach(MutatedAnimal student, string skill);
    }

    public interface ICanInteractWithTeam
    {
        void ApplyTeamInteraction(MutatedAnimal target, string command);
    }

    public interface ICanMeditate
    {
        void Meditate();
    }
}
