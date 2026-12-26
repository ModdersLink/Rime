using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using RimeLib.Shader.Frostbite1_5;
using RimeLib.Texture.Images;
using RimeLib.Toolkit.Authoring;
using RimeLib.Toolkit.Frostbite1_5;
using Xunit;

namespace RimeLib.Tests.Frostbite1_5;

/// <summary>A wall as the game shades its houses: a mask for the whole wall says where the bricks of a texture come out of its plaster.</summary>
public class LayeredSurfaceTest
{
    private const int c_Size = 256, c_Spots = 16;
    private const float c_Wall = 10, c_Repeats = 8;
    private static readonly Vector3 s_Brick = new(0.8f, 0.3f, 0.1f);

    private const string c_Relief = "shared/relief";
    private const int c_ReliefRegister = 2;

    private enum Rough
    {
        Nothing, Bricks, All
    }

    private enum File
    {
        Temp = 0, Input = 1, Constant = 2, Output = 6, Color = 8, Sampler = 10
    }

    private static uint Register(File p_File, int p_Index) => 0x80000000 | ((uint)p_File & 7) << 28 | ((uint)p_File & 0x18) << 8 | (uint)p_Index;
    private static uint To(File p_File, int p_Index) => Register(p_File, p_Index) | 0xF0000;
    private static uint From(File p_File, int p_Index, uint p_Swizzle = 0xE4) => Register(p_File, p_Index) | p_Swizzle << 16;
    private static uint[] Do(uint p_Op, params uint[] p_Operands) => [p_Op | (uint)p_Operands.Length << 24, .. p_Operands];
    private static uint[] TexCoord(File p_File, int p_Index) => Do(31, 0x80000005 | (uint)p_Index << 16, To(p_File, p_Index));
    private static ShaderProgram Program(uint p_Version, params uint[][] p_Code) => new([.. p_Code.Prepend([p_Version]).Append([0xFFFF]).SelectMany(p_C => p_C).SelectMany(BitConverter.GetBytes)]);

    /// <param name="p_HasMask">Whether green of the first texture says where the colour of the second one is. Its alpha is elsewhere.</param>
    /// <param name="p_Rough">What a third texture, of normals, lights: nothing, the bricks or all of the wall.</param>
    private static MaterialPass Pass(bool p_HasMask, Rough p_Rough = Rough.Nothing)
    {
        const uint c_Mov = 1, c_Add = 2, c_Mul = 5, c_Lrp = 18, c_TexLd = 66, c_Green = 0x55, c_Alpha = 0xFF;
        var s_Vertex = Program(0xFFFE0300, TexCoord(File.Input, 0), TexCoord(File.Input, 1), TexCoord(File.Output, 0), TexCoord(File.Output, 1),
            Do(c_Mov, To(File.Output, 0), From(File.Input, 0)), Do(c_Mov, To(File.Output, 1), From(File.Input, 1)));
        var s_Pixel = Program(0xFFFF0300, TexCoord(File.Input, 0), TexCoord(File.Input, 1),
            Do(c_TexLd, To(File.Temp, 0), From(File.Input, 0), From(File.Sampler, 0)),
            Do(c_TexLd, To(File.Temp, 1), From(File.Input, 1), From(File.Sampler, 1)),
            Do(c_Add, To(File.Temp, 2), From(File.Temp, 1, c_Alpha), From(File.Temp, 1, c_Alpha)),
            p_HasMask ? Do(c_Lrp, To(File.Temp, 3), From(File.Temp, 0, c_Green), From(File.Temp, 1), From(File.Temp, 2)) : Do(c_Mov, To(File.Temp, 3), From(File.Temp, 1)),
            Do(c_TexLd, To(File.Temp, 4), From(File.Input, 1), From(File.Sampler, 2)),
            p_Rough == Rough.Nothing ? [] : Do(c_Mul, To(File.Temp, 4), From(File.Temp, 4, c_Alpha), From(File.Temp, 3)),
            p_Rough switch
            {
                Rough.Nothing => Do(c_Mov, To(File.Color, 0), From(File.Temp, 3)),
                Rough.Bricks => Do(c_Lrp, To(File.Color, 0), From(File.Temp, 0, c_Green), From(File.Temp, 4), From(File.Temp, 3)),
                _ => Do(c_Mov, To(File.Color, 0), From(File.Temp, 4))
            });
        return new MaterialPass("wall", new Dictionary<int, string> { [0] = "house/mask", [1] = "shared/plaster", [2] = c_Relief }, 0, 0,
            new GeometryLayout([new GeometryElement(2, 0, 0, 0), new GeometryElement(2, 0, 8, 0)], 16), s_Vertex,
            [new DeclarationElement(0, 0, 1, new ShaderSemantic(5, 0)), new DeclarationElement(0, 8, 1, new ShaderSemantic(5, 1))], s_Pixel, new Dictionary<int, Vector4>());
    }

    private static (TextureImage Image, Vector4 Mean) Picture(bool p_IsColor, Func<int, int, Vector4> p_Texel)
    {
        var s_Texels = Enumerable.Range(0, c_Size * c_Size).Select(i => p_Texel(i % c_Size, i / c_Size)).ToArray();
        byte Channel(float p_Value) => (byte)MathF.Round(255 * p_Value);
        byte Color(float p_Value) => p_IsColor ? ImageImport.Srgb(p_Value) : Channel(p_Value);
        var s_Image = new TextureImage
        {
            Kind = TextureKind.Texture2D, Format = TexturePixelFormat.Argb8888, Options = p_IsColor ? TextureOptions.SrgbGamma : TextureOptions.None, Width = c_Size, Height = c_Size,
            Data = s_Texels.SelectMany(p_T => new[] { Color(p_T.X), Color(p_T.Y), Color(p_T.Z), Channel(p_T.W) }).ToArray()
        };
        ImageImport.GenerateMips(s_Image);
        return (s_Image, s_Texels.Aggregate((a, b) => a + b) / s_Texels.Length);
    }

    private static (LayeredSurface? Surface, SurfaceGeometry Geometry) Create(bool p_HasMask, float p_Light = 1, Rough p_Rough = Rough.Nothing)
    {
        var s_Random = new Random(3);
        var s_Noise = Enumerable.Range(0, 2 * c_Spots * c_Spots).Select(_ => 0.2f + 0.6f * s_Random.NextSingle()).ToArray();
        float Noise(int x, int y, int p_Kind) => s_Noise[(p_Kind * c_Spots + y * c_Spots / c_Size) * c_Spots + x * c_Spots / c_Size];
        var s_Textures = new Dictionary<string, (TextureImage?, Vector4)>
        {
            // Bricks on the right quarter of the wall.
            ["house/mask"] = Picture(false, (x, _) => new Vector4(0.5f, x < c_Size * 3 / 4 ? 0 : 1, 0.2f, 1)),
            ["shared/plaster"] = Picture(true, (x, y) => new Vector4(p_Light * s_Brick * Noise(x, y, 0), p_Light * Noise(x, y, 1))),
            [c_Relief] = (new TextureImage { Kind = TextureKind.Texture2D, Format = TexturePixelFormat.NormalDxt5, Width = 4, Height = 4, Data = new byte[16] }, new Vector4(0.5f, 0.5f, 1, 0.5f))
        };

        var s_Pass = Pass(p_HasMask, p_Rough);
        Vector2[] s_Corners = [Vector2.Zero, Vector2.UnitX, Vector2.One, Vector2.UnitY];
        var s_Geometry = new SurfaceGeometry(s_Corners.Select(p_C => new Vector3(p_C * c_Wall, 0)).ToArray(), [(0, false, s_Corners), (8, false, s_Corners.Select(p_C => p_C * c_Repeats).ToArray())], [0, 1, 2, 0, 2, 3]);
        return (LayeredSurface.Create(s_Pass, new PassRun(s_Pass, p_Register => s_Textures[s_Pass.Textures[p_Register]].Item2), p_Name => s_Textures[p_Name], s_Geometry, (1, Vector3.One)), s_Geometry);
    }

    /// <summary>A pass that blends in one way, of a shader that has the light of the sun in its table of constants or not.</summary>
    private static MaterialPass Blended(uint p_Blend, bool p_IsLit)
    {
        const uint c_Comment = 0xFFFE, c_Table = 0x42415443, c_Header = 28, c_Constant = 20;
        var s_Name = System.Text.Encoding.Latin1.GetBytes("outdoorLightKeyColor".PadRight(24, '\0')).Chunk(4).Select(p_C => BitConverter.ToUInt32(p_C)).ToArray();
        uint[] s_Constants = [c_Table, 0, 0, 0, 1, c_Header, 0, 0, c_Header + c_Constant, 0, 1, 0, 0, .. s_Name];
        var s_Shader = Program(0xFFFF0300, p_IsLit ? [c_Comment | (uint)s_Constants.Length << 16, .. s_Constants] : []);
        return Pass(false) with { State = p_Blend << 10, PixelShader = s_Shader };
    }

    [Theory]
    [InlineData("objects/barn/shaders/glass", 1, true, true)]
    [InlineData("objects/tank/shaders/lights", 0x81, true, true)]
    [InlineData("objects/glass_house/shaders/wall", 1, true, false)]
    [InlineData("objects/barn/shaders/glass", 0, true, false)]
    // Lightning, and cones of light at a lamp and on the horizon.
    [InlineData("props/lightning/shaders/lightning", 2, false, false)]
    [InlineData("objects/lamp/shaders/lightcone", 1, false, false)]
    [InlineData("props/skyline/shaders/lightcone", 2, true, false)]
    [InlineData("props/lightcone/lightcone_shader", 0x102, false, false)]
    public void LightInTheAirIsNoGlass(string p_Shader, int p_Blend, bool p_IsLit, bool p_IsGlass)
    {
        var s_Pass = Blended((uint)p_Blend, p_IsLit);

        Assert.Equal(p_IsLit, s_Pass.IsLit);
        Assert.Equal(p_IsGlass, MaterialReader.IsGlass(p_Shader, [s_Pass]));
    }

    [Fact]
    public void ATextureOfMasksIsNoPicture()
    {
        var s_Picture = Picture(true, (x, y) => new Vector4(s_Brick * ((x / 8 + y / 8) % 5 + 1) / 5, 1)).Image;
        var s_Masks = Picture(true, (x, y) => new Vector4(x / (float)c_Size, y / (float)c_Size, 0.5f, 1)).Image;
        Assert.False(MaterialReader.IsOfMasks(s_Picture));
        Assert.True(MaterialReader.IsOfMasks(s_Masks));
    }

    [Fact]
    public void ShowsBricksOnlyWhereTheMaskOfTheWallHasThem()
    {
        var (s_Surface, s_Geometry) = Create(p_HasMask: true);

        Assert.NotNull(s_Surface);
        Assert.Equal((0, "shared/plaster#a"), (s_Surface.MainMap.Offset, s_Surface.Detail?.Name));
        Assert.True(s_Surface.Error.Single > 2 * s_Surface.Error.Layered);

        s_Surface.Add(s_Geometry);
        var s_Cover = TextureTexels.Decode(new CoverSheets([s_Surface])[s_Surface], 0)!;
        var s_Side = s_Surface.Size;
        Assert.Equal(c_Size, s_Side);
        Vector3 Mean(int p_From, int p_To) => (from y in Enumerable.Range(0, s_Side) from x in Enumerable.Range(p_From, p_To - p_From) select 4 * (y * s_Side + x))
            .Aggregate(Vector3.Zero, (p_Sum, i) => p_Sum + new Vector3(s_Cover[i], s_Cover[i + 1], s_Cover[i + 2])) / (255f * s_Side * (p_To - p_From));

        // Whole plaster has no colour, whatever the colour of the texture is there.
        var (s_Plaster, s_Bricks) = (Mean(0, s_Side * 3 / 4 - 8), Mean(s_Side * 3 / 4 + 8, s_Side));
        Assert.InRange(s_Plaster.X / s_Plaster.Z, 0.97f, 1.03f);
        Assert.True(s_Bricks.X > 2 * s_Bricks.Z);
    }

    [Fact]
    public void ThePicturesNextToThatOfAModelDoNotTintIt()
    {
        // A narrow strip of a sheet of pictures, with bright blue ones on both sides, in a texel of the texture that covers the wall.
        const int c_Strip = c_Size / 32, c_From = c_Size / 2;
        const float c_Grey = 0.4f;
        var s_Textures = new Dictionary<string, (TextureImage?, Vector4)>
        {
            ["house/mask"] = Picture(false, (x, _) => new Vector4(0.5f, x < c_Size * 3 / 4 ? 0 : 1, 0.2f, 1)),
            ["shared/plaster"] = Picture(true, (x, _) => x is >= c_From and < c_From + c_Strip ? new Vector4(s_Brick, c_Grey / 2) : new Vector4(0, 0, 1, 0)),
            [c_Relief] = (null, Vector4.Zero)
        };
        var s_Pass = Pass(p_HasMask: true);
        Vector2[] s_Corners = [Vector2.Zero, Vector2.UnitX, Vector2.One, Vector2.UnitY];
        var s_Geometry = new SurfaceGeometry(s_Corners.Select(p_C => new Vector3(p_C * c_Wall, 0)).ToArray(),
            [(0, false, s_Corners), (8, false, s_Corners.Select(p_C => new Vector2(0.5f + p_C.X * c_Strip / c_Size, p_C.Y * 128)).ToArray())], [0, 1, 2, 0, 2, 3], 2);
        var s_Surface = LayeredSurface.Create(s_Pass, new PassRun(s_Pass, p_Register => s_Textures[s_Pass.Textures[p_Register]].Item2), p_Name => s_Textures[p_Name], s_Geometry, (1, Vector3.One));
        Assert.NotNull(s_Surface);
        Assert.Null(s_Surface.Detail);

        s_Surface.Add(s_Geometry);
        var s_Cover = TextureTexels.Decode(new CoverSheets([s_Surface])[s_Surface], 0)!;
        float Mean(int p_Channel) => Enumerable.Range(0, s_Cover.Length / 4).Average(i => MaterialReader.Linear(s_Cover[4 * i + p_Channel] / 255f));
        var s_Seen = 0.75f * new Vector3(c_Grey) + 0.25f * s_Brick;
        Assert.InRange(Mean(0) / s_Seen.X, 0.9f, 1.1f);
        Assert.InRange(Mean(1) / s_Seen.Y, 0.9f, 1.1f);
        Assert.InRange(Mean(2) / s_Seen.Z, 0.9f, 1.2f);
    }

    [Fact]
    public void AMaskIsPaintedWithTheColoursThatTheShaderMakesOfIt()
    {
        const float c_Alpha = 0.6f;
        const int c_Mean = 1;
        var s_Pass = Pass(p_HasMask: true) with { State = 0x10, AlphaReference = 204 };
        var s_Mask = new TextureSampler(Picture(false, (x, _) => new Vector4(0.5f, x < c_Size / 2 ? 0 : 1, 0.2f, 1)).Image);
        var s_Run = new PassRun(s_Pass, p_Register => p_Register == c_Mean ? new Vector4(s_Brick, c_Alpha) : Vector4.Zero);
        var s_Painted = s_Run.Paint(new Dictionary<int, (TextureSampler, bool)> { [0] = (s_Mask, false) }, 4, 1);

        // Grey plaster of twice the alpha on the left, and bricks on the right.
        Assert.Equal(new Vector3(2 * c_Alpha), new Vector3(s_Painted[1].X, s_Painted[1].Y, s_Painted[1].Z));
        Assert.Equal(0, Vector3.Distance(s_Brick, new Vector3(s_Painted[2].X, s_Painted[2].Y, s_Painted[2].Z)), 1e-5f);
        // What the source cuts is below a half, and nothing else is.
        Assert.True(s_Painted[1].W > 0.5f);
        Assert.Equal(0.5f * c_Alpha / 0.8f, s_Painted[2].W, 1e-4f);
        Assert.Equal(0, s_Run.Shine());
    }

    [Fact]
    public void APlantHasTheColourOfItsPartOfATexture()
    {
        // Another plant is on the right, and between the leaves the texture has a colour that is not seen.
        var s_Leaf = new Vector4(0.1f, 0.5f, 0.1f, 1);
        var s_Texture = new TextureSampler(Picture(false, (x, y) => x >= c_Size / 2 ? new Vector4(s_Brick, 1) : y < c_Size / 2 ? s_Leaf : new Vector4(1, 1, 1, 0)).Image);
        ImportedSubset Card(float p_Left) => new(0, [Vector3.Zero, Vector3.UnitX, Vector3.UnitY], [], [new(p_Left, 0), new(p_Left + 0.4f, 0), new(p_Left, 0.9f)], [0, 1, 2]);

        Assert.True(Vector4.Distance(s_Leaf, MaterialReader.Solid(s_Texture, false, [Card(0.05f)])!.Value) < 0.05f);
        Assert.True(Vector4.Distance(new Vector4(s_Brick, 1), MaterialReader.Solid(s_Texture, false, [Card(0.55f)])!.Value) < 0.05f);
        Assert.Null(MaterialReader.Solid(new TextureSampler(Picture(false, (_, _) => Vector4.Zero).Image), false, [Card(0.05f)]));
    }

    [Fact]
    public void SnowBeyondWhiteKeepsItsShades()
    {
        Vector4[] s_Snow = [new(3, 3, 3, 1), new(1.5f, 1.5f, 1.8f, 1), new(9, 9, 9, 0)];
        var s_Shown = MaterialReader.Shown(s_Snow);
        Assert.Equal(new Vector4(0.9f, 0.9f, 0.9f, 1), s_Shown[0]);
        Assert.Equal(0.45f, s_Shown[1].X, 1e-5f);
        Assert.Equal(0.54f, s_Shown[1].Z, 1e-5f);

        Assert.Equal([new Vector4(0.2f, 0.3f, 0.1f, 1)], MaterialReader.Shown([new Vector4(0.2f, 0.3f, 0.1f, 1)]));
        Assert.Equal(MaterialReader.c_Darkest, MaterialReader.Shown([new Vector4(0.001f, 0.002f, 0.001f, 1)])[0].Y, 1e-5f);
    }

    [Fact]
    public void ABurntWallIsNoDarkerThanSoot()
    {
        var (s_Surface, s_Geometry) = Create(p_HasMask: true, p_Light: 0.002f);
        Assert.NotNull(s_Surface);
        Assert.Null(s_Surface.Detail);

        s_Surface.Add(s_Geometry);
        var s_Texels = TextureTexels.Decode(new CoverSheets([s_Surface])[s_Surface], 0)!;
        var s_Mean = Enumerable.Range(0, s_Texels.Length / 4).Average(i => MaterialReader.Linear(s_Texels[4 * i] / 255f));
        Assert.InRange(s_Mean, 0.9f * MaterialReader.c_Darkest, 1.1f * MaterialReader.c_Darkest);
        Assert.Equal(0, Create(p_HasMask: true).Surface!.Lift);
    }

    [Fact]
    public void ReadsHowLightAVertexIsAfterItsTextureCoordinates()
    {
        const byte c_Half2 = 6, c_Half4 = 8;
        var s_Layout = new GeometryLayout([new GeometryElement(c_Half4, GeometryElement.Position, 0, 0), new GeometryElement(c_Half4, GeometryElement.Generic, 8, 0), new GeometryElement(c_Half2, GeometryElement.Generic, 16, 0)], 20);
        Assert.Equal([(16, true), (8, true), (12, true)], ModelReader.TexCoordSets(s_Layout));
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void HasReliefWhereMostOfItIsLitByTheNormals(int p_Rough, bool p_HasRelief) =>
        Assert.Equal(p_HasRelief, Create(p_HasMask: true, p_Rough: (Rough)p_Rough).Surface!.HasRelief(c_ReliefRegister));

    [Fact]
    public void ATextureThatOnlyCutsAMaterialIsNotItsColor()
    {
        const uint c_Mov = 1, c_TexLd = 66, c_Green = 0x55, c_OnlyAlpha = 0x80000;
        var s_Pixel = Program(0xFFFF0300, TexCoord(File.Input, 0), TexCoord(File.Input, 1),
            Do(c_TexLd, To(File.Temp, 0), From(File.Input, 0), From(File.Sampler, 0)),
            Do(c_TexLd, To(File.Color, 0), From(File.Input, 1), From(File.Sampler, 1)),
            Do(c_Mov, Register(File.Color, 0) | c_OnlyAlpha, From(File.Temp, 0, c_Green)));
        var s_Run = new PassRun(Pass(p_HasMask: false) with { PixelShader = s_Pixel }, _ => new Vector4(0.5f));
        var s_Reader = new MaterialReader(new GameContent(null!));
        Assert.False(s_Reader.IsColor(s_Run, 0, "hills/mask"));
        Assert.True(s_Reader.IsColor(s_Run, 1, "hills/picture"));
    }

    [Fact]
    public void AnUnlitPictureWithHolesIsABackdropButItsDepthIsNot()
    {
        const uint c_AlphaTested = 0x10, c_Blended = 0x400, c_Mov = 1, c_TexLd = 66, c_Def = 81, c_OnlyAlpha = 0x80000;
        uint[] s_White = [.. new[] { 1f, 1, 1, 1 }.Select(BitConverter.SingleToUInt32Bits)];
        var s_Picture = Pass(p_HasMask: false) with { State = c_AlphaTested };
        var s_Depth = s_Picture with
        {
            PixelShader = Program(0xFFFF0300, TexCoord(File.Input, 1), Do(c_Def, [To(File.Constant, 6), .. s_White]),
                Do(c_TexLd, To(File.Temp, 0), From(File.Input, 1), From(File.Sampler, 1)),
                Do(c_Mov, To(File.Color, 0), From(File.Constant, 6)),
                Do(c_Mov, Register(File.Color, 0) | c_OnlyAlpha, From(File.Temp, 0)))
        };
        Assert.Same(s_Picture, MaterialReader.Backdrop([s_Depth, s_Picture]));
        Assert.Null(MaterialReader.Backdrop([s_Depth]));
        Assert.Null(MaterialReader.Backdrop([s_Picture with { State = 0 }]));
        Assert.Null(MaterialReader.Backdrop([s_Picture, s_Picture with { State = c_Blended }]));
    }

    [Fact]
    public void ANumberInAShaderGoesBeforeAConstantOfTheSamePlace()
    {
        const uint c_Mov = 1, c_Def = 81;
        uint[] s_Number = [.. new[] { 1f, 2, 3, 4 }.Select(BitConverter.SingleToUInt32Bits)];
        var s_Program = Program(0xFFFF0300, Do(c_Def, [To(File.Constant, 6), .. s_Number]), Do(c_Mov, To(File.Color, 0), From(File.Constant, 6)));
        var s_State = s_Program.CreateState();
        s_State.Constants[6] = Vector4.One;
        s_Program.Run(s_State, (_, _) => Vector4.Zero);
        Assert.Equal(new Vector4(1, 2, 3, 4), s_State.Outputs[0]);
    }

    [Fact]
    public void LeavesAMaterialWithOneTextureAlone() => Assert.Null(Create(p_HasMask: false).Surface);
}
