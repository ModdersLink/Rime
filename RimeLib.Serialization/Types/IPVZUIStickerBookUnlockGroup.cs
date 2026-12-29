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
	/// PVZUIStickerBookUnlockGroup, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUIStickerBookUnlockGroup
	{
		/// <remarks>
		/// StickerNumberDecorator: 'CString' in PVZGW1, PVZGW2.<br/>
		/// Flags: LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: "" in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		string StickerNumberDecorator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Unlocks: 'PVZUIStickerBookUnlock[]' in PVZGW1, PVZGW2.<br/>
		/// Flags: none in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		IList<IPVZUIStickerBookUnlock> Unlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
