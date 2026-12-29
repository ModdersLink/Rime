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
	/// CoverEnterStrategy, declared in Casablanca, Havana, Incom, MOHW, NFS12, PVZGW1, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum CoverEnterStrategy
	{
		/// <remarks>MOHW: 0.</remarks>
		CoverEnterStrategy_EnterNormally,

		/// <remarks>MOHW: 1.</remarks>
		CoverEnterStrategy_SkipEnterButAlign,

		/// <remarks>MOHW: 2.</remarks>
		CoverEnterStrategy_SkipEnterDontAlign
	}
}
