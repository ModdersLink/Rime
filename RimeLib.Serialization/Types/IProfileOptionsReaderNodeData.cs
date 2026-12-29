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
	/// ProfileOptionsReaderNodeData, declared in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface IProfileOptionsReaderNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// ProfileOptions: 'ProfileOptionsGroup[]' in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<IProfileOptionsGroup?> ProfileOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
