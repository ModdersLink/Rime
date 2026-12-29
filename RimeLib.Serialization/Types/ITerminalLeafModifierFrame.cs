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
	/// TerminalLeafModifierFrame, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ITerminalLeafModifierFrame :
		IDataContainer
	{
		/// <remarks>
		/// Leafs: 'TerminalLeafData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ITerminalLeafData?> Leafs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
