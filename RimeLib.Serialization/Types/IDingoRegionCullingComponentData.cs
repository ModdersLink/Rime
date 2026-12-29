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
	/// DingoRegionCullingComponentData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoRegionCullingComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// CullingPolicyAsset: 'DingoRegionCullingPolicyAsset' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDingoRegionCullingPolicyAsset? CullingPolicyAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCulledRegions: 'CulledRegionsCollection' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { CulledRegions: null } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		ICulledRegionsCollection InCulledRegions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
