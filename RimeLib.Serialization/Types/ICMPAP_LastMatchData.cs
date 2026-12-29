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
	/// CMPAP_LastMatchData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICMPAP_LastMatchData :
		IDataContainer
	{
		/// <remarks>
		/// LastMatchUserKit: 'CMPAP_KitDataEntry' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICMPAP_KitDataEntry? LastMatchUserKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompetitionSecondaryColor: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 CompetitionSecondaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompetitionPrimaryColor: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 CompetitionPrimaryColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastMatchOpponentKit: 'CMPAP_KitDataEntry' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICMPAP_KitDataEntry? LastMatchOpponentKit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameResult: 'CMPAP_GameResult' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CMPAP_GameResult GameResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StadiumId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25, FC26.<br/>
		/// </remarks>
		int StadiumId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int BallId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerRating: 'Float32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26.<br/>
		/// </remarks>
		float PlayerRating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompetitionId: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int CompetitionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsHomeStadium: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool IsHomeStadium
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StadiumHasModernLockerRoom: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: true in FC25, FC26.<br/>
		/// </remarks>
		bool StadiumHasModernLockerRoom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
