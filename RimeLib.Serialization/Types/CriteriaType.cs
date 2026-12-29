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
	/// CriteriaType, declared in Contact, DAI, Havana, MOHW, NFS12, PVZGW1, PVZGW2, Tunguska, Venice, Warsaw.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum CriteriaType
	{
		/// <remarks>MOHW: 0.</remarks>
		CriteriaType_IAR_InARound,

		/// <remarks>MOHW: 1.</remarks>
		CriteriaType_IAR_InARoundResetIfValueNotChanged,

		/// <remarks>MOHW: 2.</remarks>
		CriteriaType_IAS_InASpawn,

		/// <remarks>MOHW: 3.</remarks>
		CriteriaType_IAS_InASpawnNotResetable,

		/// <remarks>MOHW: 4.</remarks>
		CriteriaType_IAS_InASpawnWithoutTakingDamage,

		/// <remarks>MOHW: 5.</remarks>
		CriteriaType_GLOBAL_AllTimeTotal,

		/// <remarks>MOHW: 6.</remarks>
		CriteriaType_GLOBAL_HighestValue,

		/// <remarks>MOHW: 7.</remarks>
		CriteriaType_GLOBAL_HighestValueAlways,

		/// <remarks>MOHW: 8.</remarks>
		CriteriaType_GLOBAL_HighestValueInASpawn,

		/// <remarks>MOHW: 9.</remarks>
		CriteriaType_GLOBAL_LowestValueAlways,

		/// <remarks>MOHW: 10.</remarks>
		CriteriaType_IfNotTrue,

		/// <remarks>MOHW: 11.</remarks>
		CriteriaType_IAD_InADeathStreak,

		/// <remarks>MOHW: 12.</remarks>
		CriteriaType_LAST_ITEM
	}
}
