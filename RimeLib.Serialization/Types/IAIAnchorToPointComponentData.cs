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
	/// AIAnchorToPointComponentData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IAIAnchorToPointComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// TargetPosition: 'Vec3' in Incom, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Incom, Walrus.<br/>
		/// </remarks>
		IVec3 TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorToPointBinding: 'AnchorToPointBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { AnchorToPoint: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, SkipAnchoring: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAnchored: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsAnchorActive: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnchorAimYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnchorAimPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		IAnchorToPointBinding AnchorToPointBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
