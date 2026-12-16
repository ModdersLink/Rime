using System;
using System.IO;
using RimeLib.Cmd.Attributes;
using RimeLib.CodeGen.Schema;

namespace RimeLib.Cmd.Commands.Base
{
    /// <summary>Reports the layout differences between two schemas, as Markdown. See PLAN_MULTIGAME.md, phase 2.</summary>
    [CommandDescription("Reports the layout differences between two schemas as Markdown.")]
    public class CompareSchemasCommand : Command
    {
        [CommandArgument(Description = "The first schema, e.g. schemas/Warsaw.json.")]
        public FileInfo? Left { get; set; }

        [CommandArgument(Description = "The second schema, e.g. schemas/Havana.json.")]
        public FileInfo? Right { get; set; }

        [CommandArgument(Description = "The report to write, e.g. Warsaw-Havana.md.")]
        public FileInfo? Destination { get; set; }

        public override bool Execute(ref ExecutionContext p_Context, TextWriter p_Writer)
        {
            if (Left is not { Exists: true } || Right is not { Exists: true } || Destination == null)
            {
                p_Writer.WriteLine("Usage: compare_schemas <left.json> <right.json> <report.md>");
                return false;
            }

            try
            {
                var s_Comparison = SchemaComparer.Compare(SchemaStore.Load(Left.FullName), SchemaStore.Load(Right.FullName));
                File.WriteAllText(Destination.FullName, s_Comparison.ToMarkdown());
                p_Writer.WriteLine($"{s_Comparison.Same} same, {s_Comparison.Changed.Count} different, {s_Comparison.OnlyLeft.Count} only in {s_Comparison.Left}, {s_Comparison.OnlyRight.Count} only in {s_Comparison.Right}. Wrote {Destination.FullName}.");
                return true;
            }
            catch (Exception s_Exception) when (s_Exception is IOException or InvalidDataException or System.Text.Json.JsonException)
            {
                p_Writer.WriteLine($"Could not compare: {s_Exception.Message}");
                return false;
            }
        }
    }
}
