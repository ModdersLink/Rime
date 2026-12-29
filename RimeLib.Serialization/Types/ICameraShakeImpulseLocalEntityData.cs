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
	/// CameraShakeImpulseLocalEntityData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ICameraShakeImpulseLocalEntityData :
		IEntityData
	{
		/// <remarks>
		/// Strength: 'Float32' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		float Strength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourcePositionRelative: 'Vec3' in MOHW.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		IVec3 SourcePositionRelative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShakeData: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? ShakeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
