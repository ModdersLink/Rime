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
	/// InterpolationType, declared in Beyond, Casablanca, Contact, DAI, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum InterpolationType
	{
		/// <remarks>MOHW: 0.</remarks>
		InterpolationType_None,

		/// <remarks>MOHW: 1.</remarks>
		InterpolationType_Linear,

		/// <remarks>MOHW: 2.</remarks>
		InterpolationType_CatmullRom,

		/// <remarks>MOHW: 3.</remarks>
		InterpolationType_Curves
	}
}
