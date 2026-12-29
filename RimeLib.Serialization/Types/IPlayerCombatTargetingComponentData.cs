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
	/// PlayerCombatTargetingComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// Default of TargetingComponentData.TargetReplicationType: 0 in Beyond.<br/>
	/// Default of TargetingComponentData.TargetableType: 1613880399 in Beyond.<br/>
	/// Default of TargetingComponentData.UpdateTargetFinderRaycastOnNonAuthoritativeRealms: true in Beyond.<br/>
	/// </remarks>
	public interface IPlayerCombatTargetingComponentData :
		IBeyondTargetingComponentData
	{
		/// <remarks>
		/// AimTargetPositionMinimumDistance: 'FloatProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IFloatProvider? AimTargetPositionMinimumDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationBindings: 'PlayerCombatTargetingComponentAntBinding' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { SoftTargetIsFriendly: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AimTargetAnimationPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TargetingPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, TargetingDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, AimTargetPosition: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Beyond.<br/>
		/// </remarks>
		IPlayerCombatTargetingComponentAntBinding AnimationBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseTargetMinimumDistance: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool UseTargetMinimumDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
