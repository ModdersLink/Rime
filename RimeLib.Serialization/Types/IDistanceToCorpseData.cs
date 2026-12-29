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
	/// DistanceToCorpseData, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IDistanceToCorpseData :
		ICoverScoreDataWithScoreCurve
	{
		/// <remarks>
		/// MaxTimeSinceDeath: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 60.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float MaxTimeSinceDeath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
