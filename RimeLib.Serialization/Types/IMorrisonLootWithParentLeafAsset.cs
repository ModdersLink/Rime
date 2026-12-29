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
	/// MorrisonLootWithParentLeafAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IMorrisonLootWithParentLeafAsset :
		ITerminalLeafAsset
	{
		/// <remarks>
		/// ItemDataIds: 'UInt64[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ulong> ItemDataIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Archetype: 'CharacterArchetype' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Id: 0 } in Morrison.<br/>
		/// </remarks>
		ICharacterArchetype Archetype
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
