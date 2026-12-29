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
	/// AmbientAIComponentSpawnData, declared in Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IAmbientAIComponentSpawnData :
		IExtraSpawnData
	{
		/// <summary>
		/// The type of AmbientAIComponentSpawnData.SpatialActions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IActionAliasBinding&gt;: 'ActionAliasBinding[]' from Contact, Morrison.<br/>
		/// IList&lt;ISpatialAmbientAction?&gt;: 'SpatialAmbientAction[]' from DAI.<br/>
		/// </remarks>
		public union SpatialActionsUnion(IList<IActionAliasBinding>, IList<ISpatialAmbientAction?>);

		/// <remarks>
		/// AmbientAIProximityWeightingExponent: 'Float32' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: -1.0 in Contact, DAI, Morrison.<br/>
		/// </remarks>
		float AmbientAIProximityWeightingExponent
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
		/// LimitToEnvironments: 'Boolean' in Contact, DAI, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Morrison.<br/>
		/// Default: true in Contact, DAI, Morrison.<br/>
		/// </remarks>
		bool LimitToEnvironments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
