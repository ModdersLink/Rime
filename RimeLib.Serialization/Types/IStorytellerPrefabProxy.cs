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
	/// StorytellerPrefabProxy, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStorytellerPrefabProxy :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Tags: 'MEStoryTellerTagTypeBase[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMEStoryTellerTagTypeBase?> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rules: 'StorytellerRuleBase[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStorytellerRuleBase?> Rules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Settings: 'ScatterContentSettings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Category: -1, TuningOverride: null, ShouldPersist: true } in Contact.<br/>
		/// </remarks>
		IScatterContentSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedPrefabs: 'StorytellerLinkedPrefabProxy[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStorytellerLinkedPrefabProxy> LinkedPrefabs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawningBoost: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 1.0 in Contact.<br/>
		/// </remarks>
		float SpawningBoost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawningBoostOverride: 'StorytellerPrefabProxyWeightOverride' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Condition: null, OverrideValue: 1.0, OverrideValueProvider: null } in Contact.<br/>
		/// </remarks>
		IStorytellerPrefabProxyWeightOverride SpawningBoostOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyGuid: 'Guid' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact.<br/>
		/// </remarks>
		Guid ProxyGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsMasterPrefab: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool IsMasterPrefab
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnOnAssignation: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: true in Contact.<br/>
		/// </remarks>
		bool SpawnOnAssignation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
