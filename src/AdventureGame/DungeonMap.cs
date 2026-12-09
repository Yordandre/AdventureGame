using System;
using System.Collections.Generic;
using System.Text;

namespace AdventureGame;

// BONUS: builds a text map from the Player's visited rooms.
// It only reads the existing Room graph (neighbors and doors); it never changes game state.
public static class DungeonMap
{
    private const int CellWidth = 14;

    public static string Render(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        // 1. Give each discovered room an (x, y) grid position using a breadth-first walk
        //    that starts from the first room the Player visited. NORTH is y - 1, EAST is x + 1.
        IReadOnlyList<Room> visited = player.VisitedRooms;
        Dictionary<Room, (int X, int Y)> positions = new Dictionary<Room, (int X, int Y)>();
        Queue<Room> queue = new Queue<Room>();
        positions[visited[0]] = (0, 0);
        queue.Enqueue(visited[0]);

        while (queue.Count > 0)
        {
            Room room = queue.Dequeue();
            (int x, int y) = positions[room];

            foreach ((string direction, int dx, int dy) in Directions)
            {
                Room? neighbor = room.GetNeighbor(direction);

                if (neighbor is null || positions.ContainsKey(neighbor))
                {
                    continue;
                }

                positions[neighbor] = (x + dx, y + dy);

                // Only rooms the Player has entered are explored further;
                // an unvisited neighbor is drawn as "?" but its own exits stay hidden.
                if (Contains(visited, neighbor))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        // 2. Index rooms by position so rows can be drawn left to right.
        int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
        Dictionary<(int X, int Y), Room> grid = new Dictionary<(int X, int Y), Room>();

        foreach (KeyValuePair<Room, (int X, int Y)> entry in positions)
        {
            grid[entry.Value] = entry.Key;
            minX = Math.Min(minX, entry.Value.X);
            maxX = Math.Max(maxX, entry.Value.X);
            minY = Math.Min(minY, entry.Value.Y);
            maxY = Math.Max(maxY, entry.Value.Y);
        }

        // 3. Draw each row of rooms followed by a row of vertical connectors.
        StringBuilder map = new StringBuilder();
        map.AppendLine("Dungeon Map:");

        for (int y = minY; y <= maxY; y++)
        {
            StringBuilder roomRow = new StringBuilder("  ");
            StringBuilder linkRow = new StringBuilder("  ");

            for (int x = minX; x <= maxX; x++)
            {
                grid.TryGetValue((x, y), out Room? room);
                roomRow.Append(Center(Label(room, player, visited), CellWidth));

                if (x < maxX)
                {
                    roomRow.Append(Link(room, Room.EAST, "---", "-#-"));
                }

                linkRow.Append(Center(y < maxY ? Link(room, Room.SOUTH, "|", "#") : "", CellWidth));

                if (x < maxX)
                {
                    linkRow.Append("   ");
                }
            }

            map.AppendLine(roomRow.ToString().TrimEnd());

            if (y < maxY)
            {
                map.AppendLine(linkRow.ToString().TrimEnd());
            }
        }

        map.AppendLine("Legend: [*Room*] you are here, [?] unexplored, --- or | passage, -#- or # closed door.");
        return map.ToString();
    }

    private static readonly (string Direction, int Dx, int Dy)[] Directions =
    {
        (Room.NORTH, 0, -1),
        (Room.SOUTH, 0, 1),
        (Room.EAST, 1, 0),
        (Room.WEST, -1, 0)
    };

    private static string Label(Room? room, Player player, IReadOnlyList<Room> visited)
    {
        if (room is null)
        {
            return "";
        }

        if (!Contains(visited, room))
        {
            return "[?]";
        }

        return ReferenceEquals(room, player.CurrentRoom) ? $"[*{room.Name}*]" : $"[{room.Name}]";
    }

    private static string Link(Room? room, string direction, string open, string closedDoor)
    {
        if (room?.GetNeighbor(direction) is null)
        {
            return new string(' ', open.Length);
        }

        Door? door = room.GetDoor(direction);
        return door is not null && !door.IsOpen ? closedDoor : open;
    }

    private static bool Contains(IReadOnlyList<Room> rooms, Room room)
    {
        foreach (Room candidate in rooms)
        {
            if (ReferenceEquals(candidate, room))
            {
                return true;
            }
        }

        return false;
    }

    private static string Center(string text, int width)
    {
        if (text.Length >= width)
        {
            return text;
        }

        int left = (width - text.Length) / 2;
        return new string(' ', left) + text + new string(' ', width - text.Length - left);
    }
}