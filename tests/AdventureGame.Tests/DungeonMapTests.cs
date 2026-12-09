using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class DungeonMapTests
{
    [Fact]
    public void Map_PlacesRoomsByDirectionAndMarksCurrentAndUnexplored()
    {
        Room entrance = new Room("Entrance", "A lit entrance.");
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room archive = new Room("Archive", "A dark archive.", false);
        entrance.Connect(Room.EAST, gallery);
        gallery.Connect(Room.NORTH, archive);
        Player player = new Player(entrance);

        string start = DungeonMap.Render(player);
        Assert.Contains("[*Entrance*]", start);
        Assert.Contains("---", start);
        Assert.Contains("[?]", start);
        Assert.DoesNotContain("Gallery", start);

        Assert.True(player.TryMove(Room.EAST, out _));
        string moved = DungeonMap.Render(player);
        Assert.Contains("[Entrance]", moved);
        Assert.Contains("[*Gallery*]", moved);
        Assert.Contains("|", moved);
        Assert.DoesNotContain("Archive", moved);
        Assert.Equal(2, player.VisitedRooms.Count);
    }

    [Fact]
    public void Map_ShowsClosedDoorAndDoesNotChangeState()
    {
        Room gallery = new Room("Gallery", "A lit gallery.");
        Room storage = new Room("Storage", "A lit storeroom.");
        gallery.Connect(Room.EAST, storage);
        Door door = new Door("Iron Door", new Item("Iron Key", "A key."));
        gallery.AttachDoor(Room.EAST, door);
        Player player = new Player(gallery);

        Assert.Contains("-#-", DungeonMap.Render(player));
        Assert.True(door.IsLocked);
        Assert.Same(gallery, player.CurrentRoom);
        Assert.Single(player.VisitedRooms);
    }

    [Fact]
    public void Map_CommandWorksInLightButIsSubjectToTheGrue()
    {
        string lit = Play("GO EAST", "MAP", "QUIT");
        Assert.Contains("Dungeon Map:", lit);
        Assert.Contains("[Entrance]", lit);
        Assert.Contains("[*Gallery*]", lit);
        Assert.Contains("-#-", lit);
        Assert.DoesNotContain("[Archive]", lit);

        string malformed = Play("MAP NOW", "QUIT");
        Assert.Contains("MAP takes no arguments.", malformed);

        string dark = Play("GO EAST", "GO NORTH", "MAP", "QUIT");
        Assert.Contains("You unfold your map in the dark.", dark);
        Assert.Contains("A Grue devours you.", dark);
        Assert.DoesNotContain("Dungeon Map:", dark);
    }

    private static string Play(params string[] commands)
    {
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        using StringReader input = new StringReader(string.Join(Environment.NewLine, commands));
        using StringWriter output = new StringWriter();

        try
        {
            Console.SetIn(input);
            Console.SetOut(output);
            Program.Main();
        }
        finally
        {
            Console.SetIn(originalInput);
            Console.SetOut(originalOutput);
        }

        return output.ToString();
    }
}