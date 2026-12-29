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
	/// AISoundDefaults, declared in Casablanca, Incom, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, ValueType in Incom, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IAISoundDefaults :
		IAsset
	{
		/// <remarks>
		/// Sounds: 'AISound[]' in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IAISound> Sounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
