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
	/// KeyBindings, declared in Beyond, Incom, Morrison, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IKeyBindings :
		IDataContainer
	{
		/// <remarks>
		/// Bindings: 'KeyBinding[]' in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IKeyBinding?> Bindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
