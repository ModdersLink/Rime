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
	/// AnimTangentType, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum AnimTangentType
	{
		/// <remarks>MOHW: 0.</remarks>
		kTangentFixed,

		/// <remarks>MOHW: 1.</remarks>
		kTangentLinear,

		/// <remarks>MOHW: 2.</remarks>
		kTangentFlat,

		/// <remarks>MOHW: 3.</remarks>
		kTangentStep,

		/// <remarks>MOHW: 4.</remarks>
		kTangentStepNext,

		/// <remarks>MOHW: 5.</remarks>
		kTangentSlow,

		/// <remarks>MOHW: 6.</remarks>
		kTangentFast,

		/// <remarks>MOHW: 7.</remarks>
		kTangentSmooth,

		/// <remarks>MOHW: 8.</remarks>
		kTangentClamped
	}
}
