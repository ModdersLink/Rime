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
	/// SimpleVolumetricsEffectEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ISimpleVolumetricsEffectEntityData :
		IChildEffectEntityData
	{
		/// <remarks>
		/// Emission: 'Vec3' in Incom.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom.<br/>
		/// Default: { x: 1.0, y: 0.971, z: 0.914 } in Incom.<br/>
		/// </remarks>
		IVec3 Emission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Volume: 'SimpleVolumetricsEntityData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		ISimpleVolumetricsEntityData? Volume
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnProbability: 'QualityScalableFloat' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { Low: 1.0, Medium: 1.0, High: 1.0, Ultra: 1.0 } in Incom.<br/>
		/// </remarks>
		new IQualityScalableFloat SpawnProbability
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Lifetime: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: -1.0 in Incom.<br/>
		/// </remarks>
		float Lifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Exponent: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float Exponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EmissionScale: 'Float32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 1.0 in Incom.<br/>
		/// </remarks>
		float EmissionScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
