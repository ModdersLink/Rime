using System.Numerics;

namespace LightBaker;

/// <summary>Finds the lamps that can reach a place, so that nobody has to ask all lamps of a level.</summary>
public sealed class LampCells(IEnumerable<Lamp> p_Lamps)
{
    private const float c_CellSize = 8.0f;

    private readonly Dictionary<Cell, Lamp[]> m_Lamps = p_Lamps.SelectMany(p_Lamp => FindCells(p_Lamp).Select(p_Cell => (Cell: p_Cell, Lamp: p_Lamp)))
        .GroupBy(p_Pair => p_Pair.Cell, p_Pair => p_Pair.Lamp).ToDictionary(p_Group => p_Group.Key, p_Group => p_Group.ToArray());

    public Lamp[] FindNear(Vector3 p_Place) => m_Lamps.GetValueOrDefault(Cell.At(p_Place / c_CellSize), []);

    /// <summary>The cells that the box around the light of a lamp touches.</summary>
    private static IEnumerable<Cell> FindCells(Lamp p_Lamp)
    {
        var s_Low = Cell.At((p_Lamp.Position - new Vector3(p_Lamp.Radius)) / c_CellSize);
        var s_High = Cell.At((p_Lamp.Position + new Vector3(p_Lamp.Radius)) / c_CellSize);
        return from x in Enumerable.Range(s_Low.X, s_High.X - s_Low.X + 1)
               from y in Enumerable.Range(s_Low.Y, s_High.Y - s_Low.Y + 1)
               from z in Enumerable.Range(s_Low.Z, s_High.Z - s_Low.Z + 1)
               select new Cell(x, y, z);
    }
}
