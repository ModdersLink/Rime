using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography;
using RimeLib.Math;
using RimeLib.Texture.Images;
using Xunit;

namespace RimeLib.Tests.Math;

public class StableMathTest
{
    [Fact]
    public void IsAsExactAsTheSystem()
    {
        for (var i = -400; i <= 400; i++)
        {
            var x = i / 37.0;
            Close(System.Math.Sin(x), StableMath.Sin(x));
            Close(System.Math.Cos(x), StableMath.Cos(x));
            Close(System.Math.Exp(x), StableMath.Exp(x));
            Close(System.Math.Atan2(x, 1.5), StableMath.Atan2(x, 1.5));
            Close(System.Math.Atan2(1.5, x), StableMath.Atan2(1.5, x));
            Close(System.Math.Acos(i / 400.0), StableMath.Acos(i / 400.0));
            Close(System.Math.Asin(i / 400.0), StableMath.Asin(i / 400.0));
            if (i <= 0)
                continue;
            Close(System.Math.Log2(x), StableMath.Log2(x));
            Close(System.Math.Pow(x, 2.4), StableMath.Pow(x, 2.4));
        }

        static void Close(double p_Expected, double p_Actual) => Assert.InRange(System.Math.Abs(p_Expected - p_Actual), 0, 1e-14 * System.Math.Max(1, System.Math.Abs(p_Expected)));
    }

    [Fact]
    public void HasTheEdgesOfTheSystem()
    {
        Assert.Equal(double.NegativeInfinity, StableMath.Log2(0));
        Assert.Equal(double.PositiveInfinity, StableMath.Log2(double.PositiveInfinity));
        Assert.True(double.IsNaN(StableMath.Log2(-1)));
        Assert.Equal(-1074, StableMath.Log2(double.Epsilon));
        Assert.Equal(double.PositiveInfinity, StableMath.Exp2(1024));
        Assert.Equal(System.Math.Pow(2, 1023), StableMath.Exp2(1023));
        Assert.Equal(0, StableMath.Exp2(double.NegativeInfinity));
        Assert.Equal((1, 0, 1), (StableMath.Pow(0, 0), StableMath.Pow(0, 2), StableMath.Pow(1, double.PositiveInfinity)));
        Assert.Equal(System.Math.PI, StableMath.Atan2(0, -1));
        Assert.Equal(0, StableMath.Atan2(0, 0));
    }

    /// <summary>Two installs that build the same map have to get the same files, so the last bits count too.</summary>
    [Fact]
    public void HasTheSameBitsEverywhere()
    {
        using var s_Bits = new MemoryStream();
        using var s_Writer = new BinaryWriter(s_Bits);
        var s_Matrix = StableMath.Placement(0.7f, new Vector3(3, 5, 7));
        for (var i = 1; i <= 1000; i++)
        {
            var x = i / 37.0;
            foreach (var s_Value in new[] { StableMath.Sin(x), StableMath.Cos(x), StableMath.Exp(x), StableMath.Log2(x), StableMath.Pow(x, 2.4), StableMath.Atan2(x, 1.5), StableMath.Acos(i / 1000.0) })
                s_Writer.Write(s_Value);
            var s_Point = StableMath.Lerp(StableMath.Transform(new Vector3((float)x, 1.1f, 2.3f), s_Matrix), StableMath.TransformNormal(new Vector3(0.3f, (float)x, 0.9f), s_Matrix), 0.3f);
            s_Writer.Write(s_Point.X);
            s_Writer.Write(s_Point.Y);
            s_Writer.Write(s_Point.Z);
        }

        // Both are needed to place what is in another object.
        for (var i = 1; i <= 100; i++)
        {
            Assert.True(StableMath.InvertPlacement(StableMath.Multiply(s_Matrix, StableMath.Placement(i / 7f, new Vector3(i, 0.1f, 9.7f))), out s_Matrix));
            for (var j = 0; j < 16; j++)
                s_Writer.Write(s_Matrix[j / 4, j % 4]);
        }

        Assert.Equal("14E8126C132CDC592B1561BEDD13E429E5A33B2F", Convert.ToHexString(SHA1.HashData(s_Bits.ToArray())));
    }

    [Fact]
    public void InvertsAPlacement()
    {
        var s_Matrix = Matrix4x4.CreateScale(2, 0.5f, 3) * Matrix4x4.CreateFromYawPitchRoll(0.4f, 1.1f, -0.7f) * Matrix4x4.CreateTranslation(100, -20, 35);
        Assert.True(StableMath.InvertPlacement(s_Matrix, out var s_Inverse));
        Assert.True(Matrix4x4.Invert(s_Matrix, out var s_Expected));
        var (s_Product, s_Whole) = (StableMath.Multiply(s_Matrix, s_Expected), StableMath.Multiply(s_Matrix, s_Matrix));
        for (var i = 0; i < 16; i++)
        {
            Assert.Equal(s_Expected[i / 4, i % 4], s_Inverse[i / 4, i % 4], 1e-4f);
            Assert.Equal(i % 5 == 0 ? 1 : 0, s_Product[i / 4, i % 4], 1e-4f);
            Assert.Equal((s_Matrix * s_Matrix)[i / 4, i % 4], s_Whole[i / 4, i % 4], 1e-3f);
        }

        Assert.False(StableMath.InvertPlacement(Matrix4x4.CreateScale(1, 0, 1), out _));
    }

    [Fact]
    public void StoresLinearColoursAsTheFormulaDoes()
    {
        for (var i = -10; i <= 100_010; i++)
        {
            var x = System.Math.Clamp(i / 100_000.0, 0, 1);
            var s_Exact = 255 * (x <= 0.0031308 ? 12.92 * x : 1.055 * System.Math.Pow(x, 1 / 2.4) - 0.055);
            Assert.InRange(ImageImport.Srgb(i / 100_000f) - s_Exact, -0.5001, 0.5001);
        }
    }
}
