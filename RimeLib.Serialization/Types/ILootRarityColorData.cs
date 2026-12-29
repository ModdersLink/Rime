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
	/// LootRarityColorData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface ILootRarityColorData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FallbackRarityColorValue: 'ColorListValue' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison.<br/>
		/// </remarks>
		IColorListValue FallbackRarityColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RarityColors: 'LootRarityColor[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ILootRarityColor> RarityColors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
