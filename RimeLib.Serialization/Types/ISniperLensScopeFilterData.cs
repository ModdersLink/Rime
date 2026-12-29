///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// SniperLensScopeFilterData, declared in NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12, Venice.<br/>
	/// </remarks>
	public interface ISniperLensScopeFilterData :
		IScopeFilterData
	{
		/// <remarks>
		/// ChromaticAberrationStrengths: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.2, y: 0.2 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 ChromaticAberrationStrengths
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurCenter: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.5, y: 0.5 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 BlurCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationColor1: 'Vec3' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.0, y: 0.707, z: 0.707 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec3 ChromaticAberrationColor1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationColor2: 'Vec3' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.707, y: 0.0, z: 0.707 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec3 ChromaticAberrationColor2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RadialBlendDistanceCoefficients: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 4.0, y: -0.5 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 RadialBlendDistanceCoefficients
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationDisplacement1: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: -0.002, y: 0.004 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 ChromaticAberrationDisplacement1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChromaticAberrationDisplacement2: 'Vec2' in NFS12, Venice.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: { x: 0.006, y: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IVec2 ChromaticAberrationDisplacement2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlurScale: 'Float32' in NFS12, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12, Venice.<br/>
		/// Default: 0.999 in NFS12, Venice.<br/>
		/// </remarks>
		float BlurScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorTintData: 'ColorTintData' in NFS12, Venice.<br/>
		/// Flags: none in NFS12, Venice.<br/>
		/// Default: { Contrast: { x: 1.0, y: 1.0, z: 1.0 }, Brightness: { x: 1.0, y: 1.0, z: 1.0 }, Saturation: { x: 1.0, y: 1.0, z: 1.0 }, Hue: 0.0 } in NFS12, Venice.<br/>
		/// </remarks>
		IColorTintData ColorTintData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
