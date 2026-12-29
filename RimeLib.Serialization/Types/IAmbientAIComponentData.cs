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
	/// AmbientAIComponentData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IAmbientAIComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of AmbientAIComponentData.SpatialActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IActionAliasBinding&gt;: 'ActionAliasBinding[]' from Contact, Morrison.<br/>
		/// IList&lt;ISpatialAmbientAction?&gt;: 'SpatialAmbientAction[]' from DAI.<br/>
		/// </remarks>
		public union SpatialActionsUnion(IList<IActionAliasBinding>, IList<ISpatialAmbientAction?>);

		/// <remarks>
		/// AmbientAIRange: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 300.0 in Contact, DAI.<br/>
		/// </remarks>
		float AmbientAIRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientAIProximityWeightingExponent: 'Float32' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: 3.0 in Contact, DAI, Morrison.<br/>
		/// </remarks>
		float AmbientAIProximityWeightingExponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Environments: 'Int32[]' in Contact, DAI, Morrison.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<int> Environments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpatialActions: 'ActionAliasBinding[]' in Contact, Morrison, 'SpatialAmbientAction[]' in DAI.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// </remarks>
		SpatialActionsUnion SpatialActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FallbackAction: 'AmbientAction' in Contact, DAI, Morrison.<br/>
		/// Flags: none in Contact, DAI, Morrison.<br/>
		/// </remarks>
		IAmbientAction? FallbackAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: true in Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientAutoSearchEnabled: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool AmbientAutoSearchEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnchorToSpawnLocation: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: false in Contact, DAI.<br/>
		/// </remarks>
		bool AnchorToSpawnLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimitToEnvironments: 'Boolean' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: true in Contact, DAI.<br/>
		/// </remarks>
		bool LimitToEnvironments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreyHierarchy: 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: -1 in DAI.<br/>
		/// </remarks>
		int PreyHierarchy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbientUseTetherLeash: 'Boolean' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: true in DAI.<br/>
		/// </remarks>
		bool AmbientUseTetherLeash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QueueSettings: 'AmbientActionQueueSettings' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAmbientActionQueueSettings? QueueSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocatorEntityCondition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? LocatorEntityCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActingSettings: 'AmbientActingSettings' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAmbientActingSettings? ActingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
