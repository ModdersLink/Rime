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
	/// UpdatePass, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum UpdatePass
	{
		/// <remarks>MOHW: 0.</remarks>
		UpdatePass_PreSim,

		/// <remarks>MOHW: 1.</remarks>
		UpdatePass_PostSim,

		/// <remarks>MOHW: 2.</remarks>
		UpdatePass_PostFrame,

		/// <remarks>MOHW: 3.</remarks>
		UpdatePass_FrameInterpolation,

		/// <remarks>MOHW: 4.</remarks>
		UpdatePass_PreInput,

		/// <remarks>MOHW: 5.</remarks>
		UpdatePass_PreFrame,

		/// <remarks>MOHW: 6.</remarks>
		UpdatePass_Count
	}
}
