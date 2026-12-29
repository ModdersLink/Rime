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
	/// CinematicDestructionPlaybackSequence, declared in Contact, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ICinematicDestructionPlaybackSequence
	{
		/// <remarks>
		/// SegmentTable: 'CinematicDestructionBakedSegmentGroupOrder[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionBakedSegmentGroupOrder> SegmentTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
