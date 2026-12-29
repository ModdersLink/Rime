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
	/// EcoAliasProviderScenarioNodeEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoAliasProviderScenarioNodeEntityData :
		IEcoScenarioNodeEntityData
	{
		/// <remarks>
		/// FilteredPersistence: 'FilteredPersistenceReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { PersistencePropertyFilters: null, PersistenceDefinition: { FamilyId: -1281570393, DefinitionId: 0 } } in Morrison.<br/>
		/// </remarks>
		IFilteredPersistenceReference FilteredPersistence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimePinData: 'EcosystemChannelAsset[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEcosystemChannelAsset?> RuntimePinData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SceneDependencyKey: 'AliasSceneDependencyKey' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Offset: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, PersistenceDefinitionRule: null, PinData: null, PersistencePropertyFilters: null, DataGuid: "00000000-0000-0000-0000-000000000000", PersistenceFilter: { FamilyId: -1281570393, DefinitionId: 0 }, FilterOverridePropertyId: 0, MaxDistance: -1.0, FilterOverrideInstanceId: -1, DistanceCheck: 0, DependencyType: 0, UniqueId: 0, ConnectionType: 0, FilterStaticAliasId: 0, MandatoryAlias: true, StrongAlias: false } in Morrison.<br/>
		/// </remarks>
		IAliasSceneDependencyKey SceneDependencyKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SearchLocation: 'Vec3' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Morrison.<br/>
		/// </remarks>
		IVec3 SearchLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceDefinitionRule: 'DataProviderAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IDataProviderAsset? PersistenceDefinitionRule
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AliasType: 'AliasTypeConfig' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAliasTypeConfig? AliasType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceCheck: 'AliasProviderDistanceCheck' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		AliasProviderDistanceCheck DistanceCheck
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticAliasFilterId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint StaticAliasFilterId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FilterOverridePropertyId: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint FilterOverridePropertyId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConnectionType: 'AliasProviderConnectionType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 2 in Morrison.<br/>
		/// </remarks>
		AliasProviderConnectionType ConnectionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxDistance: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: -1.0 in Morrison.<br/>
		/// </remarks>
		float MaxDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuppressValidations: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool SuppressValidations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrongAlias: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool StrongAlias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
