using System.IO;
using RimeLib.Frostbite.Db;
using RimeLib.IO;
using Xunit;

namespace RimeLib.Tests;

public class DbObjectElementTest
{
    [Fact]
    public void Doubles_KeepTheirValueAndType()
    {
        var s_Element = new DbObjectElement("value", 0.1);
        Assert.Equal((DbObjectType.Double, (object)0.1), (s_Element.Type, s_Element.Value));

        var s_Object = new DbObject();
        s_Object.AddElement(s_Element);
        var s_Read = new DbObject(new RimeReader(new MemoryStream(s_Object.Serialize())))["value"];
        Assert.Equal((DbObjectType.Double, (object)0.1), (s_Read.Type, s_Read.Value));
    }
}
