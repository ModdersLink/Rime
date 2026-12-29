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
	/// GolfAttributesCalculatorEntityData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAttributesCalculatorEntityData :
		IEntityData
	{
		/// <remarks>
		/// ClubTypeRecoveryConfigInternal: 'ClubTypeRecoveryConfig' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IClubTypeRecoveryConfig? ClubTypeRecoveryConfigInternal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferRatings: 'OfflineGolferRatings' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Power: 0, ApproachControl: 0, ShortGameRecovery: 0, ShortGameControl: 0, DrivingControl: 0, Putting: 0, ShortGameAccuracy: 0, DrivingAccuracy: 0, ApproachAccuracy: 0, ApproachRecovery: 0 } in Talladega.<br/>
		/// </remarks>
		IOfflineGolferRatings GolferRatings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallAttributes: 'GolfPhysicsAttributes' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } in Talladega.<br/>
		/// </remarks>
		IGolfPhysicsAttributes BallAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubAttributes: 'GolfPhysicsAttributes' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } in Talladega.<br/>
		/// </remarks>
		IGolfPhysicsAttributes ClubAttributes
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

		/// <remarks>
		/// ShotTypeLevel: 'ShotTypeLevel' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ShotTypeLevel ShotTypeLevel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotTypeName: 'ShotTypeName' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ShotTypeName ShotTypeName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsLPGADistance: 'Boolean' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: false in Talladega.<br/>
		/// </remarks>
		bool IsLPGADistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
