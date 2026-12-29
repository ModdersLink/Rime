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
	/// LootRangeRollLeafAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ILootRangeRollLeafAsset :
		ITerminalLeafAsset
	{
		/// <remarks>
		/// Rows: 'LootRangeRollLeafRow[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ILootRangeRollLeafRow> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxBaseRoll: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1.0 in Morrison.<br/>
		/// </remarks>
		float MaxBaseRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
