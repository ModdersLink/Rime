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
	/// PersistenceQueryEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IPersistenceQueryEntityData :
		IEntityData
	{
		/// <remarks>
		/// MatchAnyCategory: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool MatchAnyCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Categories: 'GameModeCategory[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameModeCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Key: 'GameplayInfoTagsKeyAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameplayInfoTagsKeyAsset? Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicCategory: 'GameModeCategory' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IGameModeCategory? DynamicCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyDefinition: 'PersistenceQueryDefinitionAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IPersistenceQueryDefinitionAsset? PropertyDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
