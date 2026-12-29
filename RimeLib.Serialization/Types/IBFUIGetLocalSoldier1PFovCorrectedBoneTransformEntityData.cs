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
	/// BFUIGetLocalSoldier1PFovCorrectedBoneTransformEntityData, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface IBFUIGetLocalSoldier1PFovCorrectedBoneTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// LocalTransform: 'LinearTransform' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform LocalTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bone: 'DiceBoneId' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IDiceBoneId? Bone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
