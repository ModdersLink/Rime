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
	/// AccuracyModel, declared in MOHW.
	/// General enum: its values are not any game's values, each game's enum maps to it by member name.
	/// </summary>
	public enum AccuracyModel
	{
		/// <remarks>MOHW: 0.</remarks>
		AccuracyModel_ProbabilityOfHitForEachBulletInBurst,

		/// <remarks>MOHW: 1.</remarks>
		AccuracyModel_ProbabilityOfHitForEachBulletInBurstWithVariation,

		/// <remarks>MOHW: 2.</remarks>
		AccuracyModel_ProbabilityOfAnyHitsDuringBurst
	}
}
