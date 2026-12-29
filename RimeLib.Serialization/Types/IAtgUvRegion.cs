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
	/// AtgUvRegion, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IAtgUvRegion :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RegionCameraTarget: 'Vec3' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC26.<br/>
		/// </remarks>
		IVec3 RegionCameraTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UiName: 'CString' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// Default: "" in FC26.<br/>
		/// </remarks>
		string UiName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvRegionId: 'AtgUvRegionId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgUvRegionId? UvRegionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvRegionMask: 'AtgTextureAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgTextureAsset? UvRegionMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RegionTransform: 'CraniumTransform2D' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumTransform2D RegionTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvRegionMaskChannel: 'CraniumTextureRGBAChannel' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: 0 in FC26.<br/>
		/// </remarks>
		CraniumTextureRGBAChannel UvRegionMaskChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
