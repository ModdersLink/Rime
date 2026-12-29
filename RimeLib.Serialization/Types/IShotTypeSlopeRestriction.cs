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
	/// ShotTypeSlopeRestriction, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IShotTypeSlopeRestriction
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
		/// SlopeRestriction: 'ShotSlopeRestriction' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { SlopeRestrictionType: 0, SlopeAngle: 0.0 } in Talladega.<br/>
		/// </remarks>
		IShotSlopeRestriction SlopeRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
