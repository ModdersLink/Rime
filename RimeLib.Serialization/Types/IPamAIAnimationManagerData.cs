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
	/// PamAIAnimationManagerData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamAIAnimationManagerData :
		IAIAnimationManagerData
	{
		/// <remarks>
		/// ReadinessEnumAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef ReadinessEnumAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwarenessEnumAsset: 'AntRef' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Pamplona.<br/>
		/// </remarks>
		IAntRef AwarenessEnumAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomAnimBinding: 'PamCustomAnimationBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { CustomAnimationEarlyStop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamCustomAnimationBinding CustomAnimBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttentionState: 'PamAttentionBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { CombatReadiness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, EnemyAwareness: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FastDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, GuardDeploy: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, debugCrazyBinding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamAttentionBinding AttentionState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadyBinding: 'PamReadinessEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamReadinessEnumBinding ReadyBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RelaxedBinding: 'PamReadinessEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamReadinessEnumBinding RelaxedBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnawareBinding: 'PamAwarenessEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamAwarenessEnumBinding UnawareBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwareBinding: 'PamAwarenessEnumBinding' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { Value: -1 } in Pamplona.<br/>
		/// </remarks>
		IPamAwarenessEnumBinding AwareBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimBinding: 'PamAimBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { Pitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Yaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReadyWeapon: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AnimationAllowsHit: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IPamAimBinding AimBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
