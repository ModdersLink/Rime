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
	/// CommoRoseSlotPlayerAbilityAsset, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// Default of BasicPlayerAbilityAsset.InfiniteActiveTime: true in Kingston.<br/>
	/// Default of PlayerAbilityAsset.IsSupportedOnAIPlayers: false in Kingston.<br/>
	/// </remarks>
	public interface ICommoRoseSlotPlayerAbilityAsset :
		IBasicPlayerAbilityAsset
	{
		/// <remarks>
		/// Actions: 'CommoRoseAction[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ICommoRoseAction?> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x4b0aeff3: 'PackedEnumerationInt' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Item: null } in Kingston.<br/>
		/// </remarks>
		IPackedEnumerationInt _field_0x4b0aeff3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
