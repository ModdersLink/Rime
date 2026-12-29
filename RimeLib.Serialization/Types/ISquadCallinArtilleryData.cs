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
	/// SquadCallinArtilleryData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// Default of SquadCallinBaseData.HaveLaunchPosition: false in Casablanca.<br/>
	/// </remarks>
	public interface ISquadCallinArtilleryData :
		ISquadCallinBaseData
	{
		/// <remarks>
		/// Sequence: 'SquadCallinArtillerySequenceData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ISquadCallinArtillerySequenceData?> Sequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
