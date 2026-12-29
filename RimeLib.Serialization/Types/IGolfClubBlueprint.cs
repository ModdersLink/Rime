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
	/// GolfClubBlueprint, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfClubBlueprint
	{
		/// <remarks>
		/// PhysicsAttributes: 'GolfPhysicsAttributes' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubTypeRecoveryId: 0.0, Control: 0.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } in Talladega.<br/>
		/// </remarks>
		IGolfPhysicsAttributes PhysicsAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubType: 'ClubSubtype' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ClubSubtype ClubType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
