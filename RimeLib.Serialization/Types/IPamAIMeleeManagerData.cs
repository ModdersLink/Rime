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
	/// PamAIMeleeManagerData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAIMeleeManagerData :
		IAIManagerBaseData
	{
		/// <remarks>
		/// AntMeleeGamestate: 'PamAIMeleeManagerAntBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { EnemyAnimatableID: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeInterestDirectionEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeInterestDirection: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeFineMovementEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeLocomotionOverridden: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeReady: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeFollowup: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttackOngoing: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeShotOngoing: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, MeleeAttackSuccessful: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EngagedInMeleeInteraction: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, StrikePush: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RequestReactionAttack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AttackInProgress: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AllowMeleeFromIdle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamAIMeleeManagerAntBinding AntMeleeGamestate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PamplonaDamageGSAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef PamplonaDamageGSAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCharge: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float WeaponCharge
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShotModeEnumAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef ShotModeEnumAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangedShotModeBinding: 'PamShotModeEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamShotModeEnumBinding RangedShotModeBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MeleeShotModeBinding: 'PamShotModeEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamShotModeEnumBinding MeleeShotModeBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
