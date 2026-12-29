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
	/// ManikinCharacterMetaDef, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IManikinCharacterMetaDef :
		IMarketplaceItemData
	{
		/// <remarks>
		/// Loadouts: 'ManikinLoadout[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IManikinLoadout?> Loadouts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
