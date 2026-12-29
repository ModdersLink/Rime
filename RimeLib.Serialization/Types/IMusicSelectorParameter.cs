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
	/// MusicSelectorParameter, declared in Casablanca, Contact, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Walrus.<br/>
	/// </remarks>
	public interface IMusicSelectorParameter :
		IMusicSelectorBase
	{
		/// <remarks>
		/// Parameter: 'MusicParameterData' in Casablanca, Contact, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Walrus.<br/>
		/// </remarks>
		IMusicParameterData? Parameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Selectors: 'ParameterBoundSelector[]' in Casablanca, Contact, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Walrus.<br/>
		/// </remarks>
		IList<IParameterBoundSelector?> Selectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
