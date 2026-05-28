using System;
using System.Collections.Generic;
using ExileCore2;
using ExileCore2.PoEMemory.MemoryObjects;
using Color = System.Drawing.Color;
using Vector2 = System.Numerics.Vector2;

namespace AreaGraphs;

public class AreaGraphs : BaseSettingsPlugin<AreaGraphsSettings>
{
    private readonly List<RoomInfo> _walkableRooms = [];

    public override void AreaChange(AreaInstance area)
    {
        _walkableRooms.Clear();

        var data = GameController.IngameState.Data.RawPathfindingData;
        if (data == null || data.Length == 0)
            return;

        foreach (var areaGraph in GameController.IngameState.Data.AreaGraphs)
        {
            foreach (var room in areaGraph.Rooms)
            {
                var min = room.MinCoord;
                var max = room.MaxCoord;
                var minGrid = new Vector2(min.X * 23, min.Y * 23);
                var maxGrid = new Vector2(max.X * 23, max.Y * 23);

                if (!HasWalkablePoint(data, minGrid, maxGrid))
                    continue;

                _walkableRooms.Add(new RoomInfo(minGrid, maxGrid, GetRoomSubName(room.Name)));
            }
        }
    }

    public override void Render()
    {
        if (!Settings.Enable || !GameController.Game.IngameState.IngameUi.Map.LargeMap.IsVisible)
            return;

        var playerPos = GameController.Player.GridPos;

        foreach (var room in _walkableRooms)
        {
            var isCurrentRoom = playerPos.X >= room.MinGrid.X && playerPos.X <= room.MaxGrid.X &&
                                playerPos.Y >= room.MinGrid.Y && playerPos.Y <= room.MaxGrid.Y;
            if (Settings.ShowOnlyCurrentRoom && !isCurrentRoom)
                continue;

            var color = isCurrentRoom ? Color.Lime : Color.Yellow;
            var thickness = isCurrentRoom ? Settings.LineThickness + 2 : Settings.LineThickness;
            var topLeft = GameController.IngameState.Data.GetGridMapScreenPosition(new Vector2(room.MinGrid.X, room.MinGrid.Y));
            var topRight = GameController.IngameState.Data.GetGridMapScreenPosition(new Vector2(room.MaxGrid.X, room.MinGrid.Y));
            var bottomRight = GameController.IngameState.Data.GetGridMapScreenPosition(new Vector2(room.MaxGrid.X, room.MaxGrid.Y));
            var bottomLeft = GameController.IngameState.Data.GetGridMapScreenPosition(new Vector2(room.MinGrid.X, room.MaxGrid.Y));

            Graphics.DrawLine(topLeft, topRight, thickness, color);
            Graphics.DrawLine(topRight, bottomRight, thickness, color);
            Graphics.DrawLine(bottomRight, bottomLeft, thickness, color);
            Graphics.DrawLine(bottomLeft, topLeft, thickness, color);

            if (isCurrentRoom || Settings.ShowAllNames && !Settings.ShowOnlyCurrentRoom)
            {
                var center = GameController.IngameState.Data.GetGridMapScreenPosition((room.MinGrid + room.MaxGrid) / 2);
                Graphics.DrawTextWithBackground(room.SubName, center, Color.White, Color.Black);
            }
        }
    }

    private static bool HasWalkablePoint(int[][] data, Vector2 minGrid, Vector2 maxGrid)
    {
        var rows = data.Length;
        var startY = Math.Clamp((int)minGrid.Y, 0, rows - 1);
        var endY = Math.Clamp((int)maxGrid.Y, 0, rows - 1);

        for (var y = startY; y <= endY; y++)
        {
            var row = data[y];
            var cols = row.Length;
            var startX = Math.Clamp((int)minGrid.X, 0, cols - 1);
            var endX = Math.Clamp((int)maxGrid.X, 0, cols - 1);

            for (var x = startX; x <= endX; x++)
            {
                if (row[x] > 1)
                    return true;
            }
        }

        return false;
    }

    private static string GetRoomSubName(string name)
    {
        var slashIndex = name.LastIndexOf('/');
        var fileName = slashIndex >= 0 ? name[(slashIndex + 1)..] : name;
        var dotIndex = fileName.LastIndexOf('.');
        return dotIndex > 0 ? fileName[..dotIndex] : fileName;
    }

    private readonly record struct RoomInfo(Vector2 MinGrid, Vector2 MaxGrid, string SubName);
}
