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
	/// GolfClubAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfClubAsset
	{
		/// <remarks>
		/// ClubVisualAsset: 'GolfClubVisualAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { GripItem: null, HeadItem: null, ShaftItem: null } in Talladega.<br/>
		/// </remarks>
		IGolfClubVisualAsset ClubVisualAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blueprint: 'GolfClubBlueprint' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { PhysicsAttributes: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false }, ClubType: 0 } in Talladega.<br/>
		/// </remarks>
		IGolfClubBlueprint Blueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
