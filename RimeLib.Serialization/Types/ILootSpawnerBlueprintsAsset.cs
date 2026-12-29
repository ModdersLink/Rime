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
	/// LootSpawnerBlueprintsAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface ILootSpawnerBlueprintsAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ReferencedBlueprints: 'SpatialPrefabBlueprint[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<ISpatialPrefabBlueprint?> ReferencedBlueprints
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
