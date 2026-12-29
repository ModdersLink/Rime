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
	/// AutoPlaySequenceContainer, declared in Casablanca, Pamplona, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Pamplona, Tunguska.<br/>
	/// </remarks>
	public interface IAutoPlaySequenceContainer :
		IAsset
	{
		/// <remarks>
		/// Sequences: 'AutoPlaySequence[]' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: none in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<IAutoPlaySequence> Sequences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
