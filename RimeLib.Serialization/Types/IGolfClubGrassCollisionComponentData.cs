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
	/// GolfClubGrassCollisionComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfClubGrassCollisionComponentData :
		IGrassCollisionComponentData
	{
		/// <remarks>
		/// GolfClubRenderParameters: 'GolfClubGrassColliderRenderParameters' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubHeadCenterOffset: 0.15, NumTrailingOccluders: 8, MinTrailingStrength: 0.125, ClubShaftOffset: 0.05 } in Talladega.<br/>
		/// </remarks>
		IGolfClubGrassColliderRenderParameters GolfClubRenderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
