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
	/// AudioCurveType, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum AudioCurveType
	{
		/// <remarks>MOHW: 0.</remarks>
		AudioCurveType_Spline,

		/// <remarks>MOHW: 1.</remarks>
		AudioCurveType_Smooth,

		/// <remarks>MOHW: 2.</remarks>
		AudioCurveType_Linear,

		/// <remarks>MOHW: 3.</remarks>
		AudioCurveType_NearestValue
	}
}
