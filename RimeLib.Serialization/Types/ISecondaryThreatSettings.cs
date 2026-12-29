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
	/// SecondaryThreatSettings, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface ISecondaryThreatSettings :
		IDataContainer
	{
		/// <remarks>
		/// SecondaryEnemiesScore: 'CoverQueryScoreData' in Incom, Walrus.<br/>
		/// Flags: none in Incom, Walrus.<br/>
		/// </remarks>
		ICoverQueryScoreData? SecondaryEnemiesScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistanceCoverToEnemy: 'Float32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 20.0 in Incom, Walrus.<br/>
		/// </remarks>
		float MaxDistanceCoverToEnemy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxEnemyToUseForScoring: 'Int32' in Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus.<br/>
		/// Default: 4 in Incom, Walrus.<br/>
		/// </remarks>
		int MaxEnemyToUseForScoring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
