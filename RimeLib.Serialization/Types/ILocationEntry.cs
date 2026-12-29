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
	/// LocationEntry, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Roboto.<br/>
	/// </remarks>
	public interface ILocationEntry
	{
		/// <remarks>
		/// Movies: 'MovieEntry[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IMovieEntry> Movies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationTag: 'GameplayTag' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayTag? LocationTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
