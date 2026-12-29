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
	/// ConditionType, declared in Beyond, Casablanca, Contact, DAI, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Genesis, Glacier, Havana, Incom, Jupiter, Kingston, MOHW, Madden25, Madden26, Morrison, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum ConditionType
	{
		/// <remarks>MOHW: 0.</remarks>
		ConditionType_And,

		/// <remarks>MOHW: 1.</remarks>
		ConditionType_Or,

		/// <remarks>MOHW: 2.</remarks>
		ConditionType_XOr,

		/// <remarks>MOHW: 3.</remarks>
		ConditionType_Equal,

		/// <remarks>MOHW: 4.</remarks>
		ConditionType_Less,

		/// <remarks>MOHW: 5.</remarks>
		ConditionType_Greater,

		/// <remarks>MOHW: 6.</remarks>
		ConditionType_LessOrEqual,

		/// <remarks>MOHW: 7.</remarks>
		ConditionType_GreaterOrEqual
	}
}
