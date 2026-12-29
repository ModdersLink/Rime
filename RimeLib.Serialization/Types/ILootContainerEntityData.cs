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
	/// LootContainerEntityData, declared in Beyond, Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI.<br/>
	/// Default of SpawnLootEntityData.LootSource: 1 in Beyond.<br/>
	/// </remarks>
	public interface ILootContainerEntityData :
		ISpawnLootEntityData,
		ISpatialEntityData
	{
		/// <remarks>
		/// Loot: 'LootDropObject' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILootDropObject? Loot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Tags: 'LootTag[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILootTag> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LootTags: 'LootTagging' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILootTagging? LootTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenerateOnlyOnce: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool GenerateOnlyOnce
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutomaticallyGiveToPlayer: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool AutomaticallyGiveToPlayer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowDeconstruction: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool AllowDeconstruction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultProperties: 'LootContainerData' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ILootContainerData? DefaultProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
