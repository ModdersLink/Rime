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
	/// StatEventCollection, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStatEventCollection :
		ITreeBase,
		IDiceTreeBase
	{
		/// <remarks>
		/// Events: 'StatEventData[]' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IList<IStatEventData?> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
