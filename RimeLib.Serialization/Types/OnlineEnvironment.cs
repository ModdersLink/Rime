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
	/// OnlineEnvironment, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, Genesis, Glacier, Havana, Incom, Kingston, MOHW, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum OnlineEnvironment
	{
		/// <remarks>MOHW: -1.</remarks>
		OnlineEnvironment_NoneSelected,

		/// <remarks>MOHW: 0.</remarks>
		OnlineEnvironment_Development,

		/// <remarks>MOHW: 1.</remarks>
		OnlineEnvironment_Test,

		/// <remarks>MOHW: 2.</remarks>
		OnlineEnvironment_Certification,

		/// <remarks>MOHW: 3.</remarks>
		OnlineEnvironment_Production,

		/// <remarks>MOHW: 4.</remarks>
		OnlineEnvironment_Count
	}
}
