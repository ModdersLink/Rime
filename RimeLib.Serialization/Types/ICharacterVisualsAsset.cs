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
	/// CharacterVisualsAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ICharacterVisualsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// HairRootColor: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 1.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 HairRootColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairTipColor: 'Vec3' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Talladega.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Talladega.<br/>
		/// </remarks>
		IVec3 HairTipColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisualNames: 'CharacterVisualNames' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { LikenessName: "", OutfitInfos: null } in Talladega.<br/>
		/// </remarks>
		ICharacterVisualNames VisualNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointScales: 'JointScaleOverrideInfo[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IJointScaleOverrideInfo> JointScales
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
