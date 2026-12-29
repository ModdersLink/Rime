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
	/// DamageBasedSelectionPlayerList, declared in Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Whiteshark.<br/>
	/// </remarks>
	public interface IDamageBasedSelectionPlayerList :
		IDataContainer
	{
		/// <remarks>
		/// Players: 'DamageBasedSelectionPlayer[]' in Whiteshark.<br/>
		/// Flags: none in Whiteshark.<br/>
		/// </remarks>
		IList<IDamageBasedSelectionPlayer?> Players
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
