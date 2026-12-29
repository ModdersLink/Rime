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
	/// CareerUtilitiesData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface ICareerUtilitiesData :
		IEntityData
	{
		/// <remarks>
		/// GolferIdContainer: 'GolferIdContainer' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Gamertag: "", BlazeId: 0, CapId: "", GolferAnimId: 14, GolferId: 39, GolferSourceType: 0 } in Talladega.<br/>
		/// </remarks>
		IGolferIdContainer GolferIdContainer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferFullName: 'CString' in Talladega.<br/>
		/// Flags: LayoutImmutable in Talladega.<br/>
		/// Default: "" in Talladega.<br/>
		/// </remarks>
		string GolferFullName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stage: 'CareerStage' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { RoundIndex: 0, SeasonIndex: 0, SubSeasonIndex: 0, EventSetPairIndex: 0, IsInPlayoffs: false } in Talladega.<br/>
		/// </remarks>
		ICareerStage Stage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Realm: 'Realm' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CareerGolferId: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		int CareerGolferId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
