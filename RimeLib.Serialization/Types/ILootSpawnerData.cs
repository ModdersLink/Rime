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
	/// LootSpawnerData, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILootSpawnerData :
		IEntityData
	{
		/// <remarks>
		/// LootSpawnerTags: 'NFSItemTags' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// Default: { Tags: null, TagIds: null, HasBeenBuilt: false } in Excalibur.<br/>
		/// </remarks>
		INFSItemTags LootSpawnerTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferencedBlueprints: 'LootSpawnerBlueprintsAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ILootSpawnerBlueprintsAsset? ReferencedBlueprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
