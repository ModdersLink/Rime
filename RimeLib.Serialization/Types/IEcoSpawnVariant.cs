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
	/// EcoSpawnVariant, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IEcoSpawnVariant
	{
		/// <remarks>
		/// TemplateBundleRef: 'BlueprintBundleReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference TemplateBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BpBundleRef: 'BlueprintBundleReference' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Settings: { BundleSettingsInfo: { GroupName: "", GroupIdentifier: 0 }, Heap: { InitialSize: 0, HeapType: -644799530, AllowGrow: true } }, Parents: null, AutoLoadBundles: null, ParentBlueprintBundleReference: null, Name: "", ContainsControllable: false } in Morrison.<br/>
		/// </remarks>
		IBlueprintBundleReference BpBundleRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalBundleReferences: 'EcosystemBundleRef[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEcosystemBundleRef> AdditionalBundleReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalDSDReferences: 'EcoDynamicSpawnData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEcoDynamicSpawnData?> AdditionalDSDReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResolvedResourceCosts: 'ResolvedResourceCost[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IResolvedResourceCost> ResolvedResourceCosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentDataId: 'UInt64' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ulong ContentDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AliasEntityDependencies: 'AliasEntityDependencyKey[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAliasEntityDependencyKey> AliasEntityDependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AliasSceneDependencies: 'AliasSceneDependencyKey[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IAliasSceneDependencyKey> AliasSceneDependencies
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceOverride: 'PersistenceDefinitionRuntimeRef_Owned' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { FamilyId: -1281570393, DefinitionId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceDefinitionRuntimeRef_Owned PersistenceOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PersistenceDefinition: 'PersistenceDefinitionRuntimeRef_Shared' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { FamilyId: -1281570393, DefinitionId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceDefinitionRuntimeRef_Shared PersistenceDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariantResourceCost: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint VariantResourceCost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
