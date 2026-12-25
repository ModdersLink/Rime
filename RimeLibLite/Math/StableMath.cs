using System;
using System.Numerics;

namespace RimeLib.Math
{
    /// <summary>
    /// Functions that give the same bits on every computer, for content that is built on several and has to be the same
    /// on each. The ones of <see cref="System.Math"/> are the operating system's, whose last bits differ, and some of
    /// System.Numerics (Lerp, Transform, TransformNormal, Invert and the product of matrices) round once less on a processor
    /// that multiplies and adds in one step. These only add, multiply, divide and take square roots, which are exact by IEEE 754,
    /// in double precision; the error is some units of the last place of that.
    /// </summary>
    public static class StableMath
    {
        // Of pi / 2, in parts that are exact when they are multiplied by a small integer.
        private const double c_HalfPi1 = 1.5707963267341256, c_HalfPi2 = 6.077100506303966e-11, c_HalfPi3 = 2.0222662487959506e-21;
        private const double c_Ln2 = 0.6931471805599453;
        private const int c_ExponentBias = 1023, c_MantissaBits = 52;

        /// <summary>The coefficients from the highest power down.</summary>
        private static double Polynomial(double p_X, ReadOnlySpan<double> p_Coefficients)
        {
            var s_Sum = 0.0;
            foreach (var s_Coefficient in p_Coefficients)
                s_Sum = s_Sum * p_X + s_Coefficient;
            return s_Sum;
        }

        public static double Log2(double p_X)
        {
            if (!(p_X > 0) || double.IsPositiveInfinity(p_X))
                return p_X == 0 ? double.NegativeInfinity : p_X > 0 ? p_X : double.NaN;
            if (!double.IsNormal(p_X))
                return Log2(p_X * (1L << c_MantissaBits)) - c_MantissaBits;

            var s_Bits = BitConverter.DoubleToInt64Bits(p_X);
            var s_Exponent = (int)(s_Bits >> c_MantissaBits) - c_ExponentBias;
            var s_Mantissa = BitConverter.Int64BitsToDouble(s_Bits & (1L << c_MantissaBits) - 1 | (long)c_ExponentBias << c_MantissaBits);
            if (s_Mantissa > 1.4142135623730951)
                (s_Mantissa, s_Exponent) = (s_Mantissa / 2, s_Exponent + 1);

            // ln(m) = 2 atanh((m - 1) / (m + 1))
            var t = (s_Mantissa - 1) / (s_Mantissa + 1);
            return s_Exponent + 2 / c_Ln2 * t * Polynomial(t * t, [1.0 / 21, 1.0 / 19, 1.0 / 17, 1.0 / 15, 1.0 / 13, 1.0 / 11, 1.0 / 9, 1.0 / 7, 1.0 / 5, 1.0 / 3, 1]);
        }

        /// <summary>Two to the power.</summary>
        public static double Exp2(double p_X)
        {
            if (double.IsNaN(p_X))
                return p_X;
            if (p_X >= c_ExponentBias + 1)
                return double.PositiveInfinity;
            // What is left out are only the smallest numbers, which have fewer bits.
            if (p_X <= -c_ExponentBias)
                return 0;

            var s_Whole = System.Math.Floor(p_X + 0.5);
            var s_Result = Polynomial((p_X - s_Whole) * c_Ln2,
            [
                1 / 6227020800.0, 1 / 479001600.0, 1 / 39916800.0, 1 / 3628800.0, 1 / 362880.0, 1 / 40320.0, 1 / 5040.0, 1 / 720.0, 1 / 120.0, 1 / 24.0, 1 / 6.0, 0.5, 1, 1,
            ]);
            // In two steps, as the first one alone may be above the largest number.
            var s_Half = (int)s_Whole / 2;
            return s_Result * Scale(s_Half) * Scale((int)s_Whole - s_Half);
        }

        private static double Scale(int p_Exponent) => BitConverter.Int64BitsToDouble((long)(p_Exponent + c_ExponentBias) << c_MantissaBits);

        public static double Exp(double p_X) => Exp2(p_X / c_Ln2);

        /// <summary>For a base that is not negative.</summary>
        public static double Pow(double p_X, double p_Y) => p_Y == 0 || p_X == 1 ? 1 : p_X == 0 ? p_Y > 0 ? 0 : double.PositiveInfinity : Exp2(p_Y * Log2(p_X));

        public static (double Sin, double Cos) SinCos(double p_X)
        {
            // Past this the parts of pi / 2 are not exact, and nothing here turns so often.
            if (!(System.Math.Abs(p_X) < 1e6))
                return double.IsFinite(p_X) ? SinCos(System.Math.IEEERemainder(p_X, 2 * System.Math.PI)) : (double.NaN, double.NaN);

            var s_Quarter = System.Math.Floor(p_X / (System.Math.PI / 2) + 0.5);
            var x = p_X - s_Quarter * c_HalfPi1 - s_Quarter * c_HalfPi2 - s_Quarter * c_HalfPi3;
            var s_Square = x * x;
            var s_Sin = x * Polynomial(s_Square, [1 / 355687428096000.0, -1 / 1307674368000.0, 1 / 6227020800.0, -1 / 39916800.0, 1 / 362880.0, -1 / 5040.0, 1 / 120.0, -1 / 6.0, 1]);
            var s_Cos = Polynomial(s_Square, [1 / 20922789888000.0, -1 / 87178291200.0, 1 / 479001600.0, -1 / 3628800.0, 1 / 40320.0, -1 / 720.0, 1 / 24.0, -0.5, 1]);
            return ((int)s_Quarter & 3) switch
            {
                0 => (s_Sin, s_Cos),
                1 => (s_Cos, -s_Sin),
                2 => (-s_Sin, -s_Cos),
                _ => (-s_Cos, s_Sin),
            };
        }

        public static double Sin(double p_X) => SinCos(p_X).Sin;

        public static double Cos(double p_X) => SinCos(p_X).Cos;

        /// <summary>The arc tangent of a number from 0 to 1.</summary>
        private static double Atan(double p_X)
        {
            // Half the angle twice.
            var s_Half = p_X / (1 + System.Math.Sqrt(1 + p_X * p_X));
            var s_Quarter = s_Half / (1 + System.Math.Sqrt(1 + s_Half * s_Half));
            return 4 * s_Quarter * Polynomial(s_Quarter * s_Quarter,
                [1.0 / 25, -1.0 / 23, 1.0 / 21, -1.0 / 19, 1.0 / 17, -1.0 / 15, 1.0 / 13, -1.0 / 11, 1.0 / 9, -1.0 / 7, 1.0 / 5, -1.0 / 3, 1]);
        }

        public static double Atan2(double p_Y, double p_X)
        {
            var (y, x) = (System.Math.Abs(p_Y), System.Math.Abs(p_X));
            if (double.IsNaN(y + x))
                return double.NaN;
            var s_Angle = y == x ? y == 0 ? 0 : System.Math.PI / 4 : y < x ? Atan(y / x) : System.Math.PI / 2 - Atan(x / y);
            return System.Math.CopySign(double.IsNegative(p_X) ? System.Math.PI - s_Angle : s_Angle, p_Y);
        }

        public static double Asin(double p_X) => Atan2(p_X, System.Math.Sqrt((1 - p_X) * (1 + p_X)));

        public static double Acos(double p_X) => Atan2(System.Math.Sqrt((1 - p_X) * (1 + p_X)), p_X);

        public static float Lerp(float p_From, float p_To, float p_Share) => p_From * (1 - p_Share) + p_To * p_Share;

        public static Vector2 Lerp(Vector2 p_From, Vector2 p_To, float p_Share) => p_From * (1 - p_Share) + p_To * p_Share;

        public static Vector3 Lerp(Vector3 p_From, Vector3 p_To, float p_Share) => p_From * (1 - p_Share) + p_To * p_Share;

        public static Vector4 Lerp(Vector4 p_From, Vector4 p_To, float p_Share) => p_From * (1 - p_Share) + p_To * p_Share;

        public static Vector2 Transform(Vector2 p_Point, Matrix3x2 p_Matrix) =>
            new Vector2(p_Matrix.M11, p_Matrix.M12) * p_Point.X + new Vector2(p_Matrix.M21, p_Matrix.M22) * p_Point.Y + new Vector2(p_Matrix.M31, p_Matrix.M32);

        public static Vector3 Transform(Vector3 p_Point, Matrix4x4 p_Matrix) => TransformNormal(p_Point, p_Matrix) + p_Matrix.Translation;

        public static Vector3 TransformNormal(Vector3 p_Normal, Matrix4x4 p_Matrix) =>
            new Vector3(p_Matrix.M11, p_Matrix.M12, p_Matrix.M13) * p_Normal.X + new Vector3(p_Matrix.M21, p_Matrix.M22, p_Matrix.M23) * p_Normal.Y +
            new Vector3(p_Matrix.M31, p_Matrix.M32, p_Matrix.M33) * p_Normal.Z;

        /// <summary>The left placement, within the right one.</summary>
        public static Matrix4x4 Multiply(Matrix4x4 p_Left, Matrix4x4 p_Right)
        {
            Vector4 Row(float p_X, float p_Y, float p_Z, float p_W) =>
                new Vector4(p_Right.M11, p_Right.M12, p_Right.M13, p_Right.M14) * p_X + new Vector4(p_Right.M21, p_Right.M22, p_Right.M23, p_Right.M24) * p_Y +
                new Vector4(p_Right.M31, p_Right.M32, p_Right.M33, p_Right.M34) * p_Z + new Vector4(p_Right.M41, p_Right.M42, p_Right.M43, p_Right.M44) * p_W;

            var a = Row(p_Left.M11, p_Left.M12, p_Left.M13, p_Left.M14);
            var b = Row(p_Left.M21, p_Left.M22, p_Left.M23, p_Left.M24);
            var c = Row(p_Left.M31, p_Left.M32, p_Left.M33, p_Left.M34);
            var d = Row(p_Left.M41, p_Left.M42, p_Left.M43, p_Left.M44);
            return new Matrix4x4(a.X, a.Y, a.Z, a.W, b.X, b.Y, b.Z, b.W, c.X, c.Y, c.Z, c.W, d.X, d.Y, d.Z, d.W);
        }

        /// <summary>The inverse of a placement, a matrix whose last column is 0, 0, 0, 1; false for one that flattens.</summary>
        public static bool InvertPlacement(Matrix4x4 m, out Matrix4x4 p_Inverse)
        {
            double a = m.M11, b = m.M12, c = m.M13, d = m.M21, e = m.M22, f = m.M23, g = m.M31, h = m.M32, i = m.M33, x = m.M41, y = m.M42, z = m.M43;
            double s_A = e * i - f * h, s_B = c * h - b * i, s_C = b * f - c * e;
            var s_Determinant = a * s_A + d * s_B + g * s_C;
            p_Inverse = default;
            if (s_Determinant == 0 || !double.IsFinite(s_Determinant))
                return false;

            (s_A, s_B, s_C) = (s_A / s_Determinant, s_B / s_Determinant, s_C / s_Determinant);
            double s_D = (f * g - d * i) / s_Determinant, s_E = (a * i - c * g) / s_Determinant, s_F = (c * d - a * f) / s_Determinant;
            double s_G = (d * h - e * g) / s_Determinant, s_H = (b * g - a * h) / s_Determinant, s_I = (a * e - b * d) / s_Determinant;
            p_Inverse = new Matrix4x4((float)s_A, (float)s_B, (float)s_C, 0, (float)s_D, (float)s_E, (float)s_F, 0, (float)s_G, (float)s_H, (float)s_I, 0,
                (float)-(x * s_A + y * s_D + z * s_G), (float)-(x * s_B + y * s_E + z * s_H), (float)-(x * s_C + y * s_F + z * s_I), 1);
            return true;
        }

        /// <summary>A turn around the up axis, and then a move.</summary>
        public static Matrix4x4 Placement(float p_Turn, Vector3 p_At)
        {
            var (s_Sin, s_Cos) = SinCos(p_Turn);
            var (s, c) = ((float)s_Sin, (float)s_Cos);
            return new Matrix4x4(c, 0, -s, 0, 0, 1, 0, 0, s, 0, c, 0, p_At.X, p_At.Y, p_At.Z, 1);
        }
    }
}
