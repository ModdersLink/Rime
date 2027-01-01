using System.Linq;
using System.Reflection;
using RimeLib.Serialization.Frostbite2021_1.Ebx;
using Xunit;

namespace RimeLib.Tests.Serialization;

/// <summary>The order of fields in files that have more of them than the game's type information.</summary>
public class FieldOrderTest
{
    private const string c_Common = "Transform ColorValue Color TransformPivot Text ";

    private const string c_Widget = "WidgetTransform ColorValue Color TransformPivot InclusionSettings Text ";

    private static string[] StoredIn(string p_Game, string p_Type)
    {
        var s_Type = Assembly.Load("RimeLib.Serialization." + p_Game).GetTypes().Single(p_Known => p_Known.Name == p_Type);
        return FieldOrder.WithUnnamed(s_Type).Select(p_Layouts => string.Join(' ', p_Layouts[0].Fields.Select(p_Field => p_Field.Property.Name))).ToArray();
    }

    /// <summary>Which is only so if the fields the game has come out where it has them.</summary>
    [Theory]
    [InlineData("Kingston")]
    [InlineData("Beyond")]
    [InlineData("Excalibur")]
    [InlineData("Morrison")]
    [InlineData("Talladega")]
    [InlineData("FC25")]
    [InlineData("FC26")]
    [InlineData("Madden25")]
    [InlineData("Madden26")]
    [InlineData("Dingo")]
    [InlineData("Glacier")]
    public void TheOrderOfEveryGame_IsCalculated(string p_Game)
    {
        Assert.Equal(3, StoredIn(p_Game, "RimeElementBaseData").Length);
        Assert.Equal(2, StoredIn(p_Game, "RimeLayerEntityData").Length);
        Assert.Equal(2, StoredIn(p_Game, "RimeWidgetReferenceBaseData").Length);
    }

    [Theory]
    [InlineData("Kingston", 0, c_Common + "VerticalLayout HorizontalLayout Padding Id Height InstanceNameHash BlendMode Width Alpha FitWidthToContent Visible FitHeightToContent")]
    [InlineData("Excalibur", 1, c_Common + "InstanceName VerticalLayout HorizontalLayout Padding InstanceNameHash Number Height Width BlendMode Alpha FitHeightToContent Visible FitWidthToContent")]
    [InlineData("Beyond", 2, c_Common + "VerticalLayout HorizontalLayout Padding Height InstanceNameHash Width Alpha BlendMode FitHeightToContent Visible FitWidthToContent")]
    [InlineData("Glacier", 0, c_Common + "VerticalLayout HorizontalLayout HeightConstraint Padding Id WidthConstraint InstanceNameHash Height BlendMode Alpha Width Visible FitHeightToContent FitWidthToContent")]
    public void Elements_AreInTheOrderOfTheGamesFiles(string p_Game, int p_Added, string p_Order) => Assert.Equal(p_Order, StoredIn(p_Game, "RimeElementBaseData")[p_Added]);

    /// <summary>Some of the fields are known only by where they are in memory.</summary>
    [Fact]
    public void RenamedFields_AreToldByTheirPlace()
    {
        var s_Type = Assembly.Load("RimeLib.Serialization.Dingo").GetTypes().Single(p_Type => p_Type.Name == "RimeElementBaseData");
        var s_Stored = FieldOrder.WithUnnamed(s_Type).Last()[0].Fields;
        var s_Memory = TypeLayout.Of(s_Type)[0].Fields.Select(p_Field => p_Field.Property).ToList();

        // The text, then the second layout, the first one, the second constraint, the padding and the first constraint
        Assert.Equal([0, 1, 2, 3, -1, 5, 4, 8, 6, 7, 10, 9, 11, 12, 13, 14, 16, 15], s_Stored.Select(p_Field => s_Memory.IndexOf(p_Field.Property)));
    }

    [Theory]
    [InlineData("Kingston", 0, "InclusionSettings Text Elements Id Visible")]
    [InlineData("Glacier", 0, "InclusionSettings Text Elements Id Visible")]
    [InlineData("Excalibur", 1, "InclusionSettings Text Elements Visible")]
    [InlineData("Dingo", 1, "InclusionSettings Elements Text Visible")]
    public void Layers_AreInTheOrderOfTheGamesFiles(string p_Game, int p_Added, string p_Order) => Assert.Equal(p_Order, StoredIn(p_Game, "RimeLayerEntityData")[p_Added]);

    [Theory]
    [InlineData("Kingston", 0, c_Widget + "VerticalLayout HorizontalLayout Id Padding Alpha CreationTime Height Width FlowDirection FitHeightToContent UseWidgetHeight Visible UseWidgetWidth FitWidthToContent")]
    [InlineData("Excalibur", 1, c_Widget + "InstanceName VerticalLayout HorizontalLayout Padding CreationTime InstanceNameHash FlowDirection Width Alpha Height FitWidthToContent FitHeightToContent Visible UseWidgetWidth UseWidgetHeight")]
    [InlineData("Beyond", 1, c_Widget + "VerticalLayout HorizontalLayout Padding Height CreationTime Alpha Width FlowDirection FitHeightToContent Visible UseWidgetHeight UseWidgetWidth FitWidthToContent")]
    [InlineData("Glacier", 0, c_Widget + "HorizontalLayout VerticalLayout Id Padding HeightConstraint WidthConstraint Alpha FlowDirection CreationTime Height Width FitWidthToContent FitHeightToContent UseWidgetHeight Visible UseWidgetWidth UseWidgetFitHeightToContent UseWidgetFitWidthToContent")]
    public void Widgets_AreInTheOrderOfTheGamesFiles(string p_Game, int p_Added, string p_Order) => Assert.Equal(p_Order, StoredIn(p_Game, "RimeWidgetReferenceBaseData")[p_Added]);
}
