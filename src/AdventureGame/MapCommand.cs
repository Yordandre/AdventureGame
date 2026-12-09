using System;

namespace AdventureGame;

// BONUS: Dungeon Map Feature. MAP is an ordinary gameplay command, so it follows
// the same recognition -> syntax -> Grue -> Execute pipeline as every other ICommand.
public class MapCommand : ICommand
{
    public string Verb => ICommand.MAP;

    public bool HasValidArguments(string[] words, out string message)
    {
        if (words.Length == 1)
        {
            message = string.Empty;
            return true;
        }

        message = $"{Verb} takes no arguments.";
        return false;
    }

    public void Execute(Player player, string target)
    {
        Console.Write(DungeonMap.Render(player));
    }

    public string DescribeInterruptedAttempt()
    {
        return "You unfold your map in the dark. Something is drawn to the rustling paper.";
    }
}