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
	/// ShotTypeDistanceRestriction, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IShotTypeDistanceRestriction
	{
		/// <remarks>
		/// AllowedShotTypes: 'ShotTypeName[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<ShotTypeName> AllowedShotTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceRestriction: 'ShotDistanceRestriction' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { DistanceRestrictionType: 0, GolferToPinDistance: 0.0 } in Talladega.<br/>
		/// </remarks>
		IShotDistanceRestriction DistanceRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
