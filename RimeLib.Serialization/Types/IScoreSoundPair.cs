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
	/// ScoreSoundPair, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW.<br/>
	/// </remarks>
	public interface IScoreSoundPair
	{
		/// <remarks>
		/// ScoreMeasuring: 'StatEvent' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		StatEvent ScoreMeasuring
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreSounds: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> ScoreSounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
