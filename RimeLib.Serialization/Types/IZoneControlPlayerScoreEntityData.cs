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
	/// ZoneControlPlayerScoreEntityData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IZoneControlPlayerScoreEntityData :
		IEntityData
	{
		/// <remarks>
		/// PlayerList: 'QueryEntityResult' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { QueryEntityResultUniquID: 0, Unused: 0 } in Casablanca, { PointerCastToInt: 0 } in Tunguska.<br/>
		/// </remarks>
		IQueryEntityResult PlayerList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
