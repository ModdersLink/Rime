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
	/// AwarenessReactionConfig, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAwarenessReactionConfig :
		IOwnedDataContainerPolicyAsset
	{
		/// <remarks>
		/// Scenarios: 'AwarenessReactionScenario[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAwarenessReactionScenario?> Scenarios
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessReactionTypeMappings: 'AwarenessReactionTypeMapping[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAwarenessReactionTypeMapping> AwarenessReactionTypeMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineOfSightParams: 'AwarenessReactionLineOfSightParams' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { MaxDistance: 20.0, RefreshInterval: 2.5, ConeHalfAngle: 45.0, ConeHalfAngleCos: -1.0 } in Glacier.<br/>
		/// </remarks>
		IAwarenessReactionLineOfSightParams LineOfSightParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SquadReactionCooldown: 'AIFloatRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 25.0, Min: 10.0 } in Glacier.<br/>
		/// </remarks>
		IAIFloatRange SquadReactionCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AgentReactionCooldown: 'AIFloatRange' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Max: 20.0, Min: 12.0 } in Glacier.<br/>
		/// </remarks>
		IAIFloatRange AgentReactionCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa1a222f8: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 30.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xa1a222f8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
