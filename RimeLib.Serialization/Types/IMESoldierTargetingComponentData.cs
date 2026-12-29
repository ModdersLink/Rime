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
	/// MESoldierTargetingComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMESoldierTargetingComponentData :
		ITargetingComponentData
	{
		/// <remarks>
		/// SoldierTargetingBinding: 'MESoldierTargetingComponentBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { AimingPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingFriendly: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AimingDistance: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, DistanceToTarget: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, WorldAngleToTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToTargetYaw: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleToTargetPitch: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, TargetInLineOfSight: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMESoldierTargetingComponentBinding SoldierTargetingBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingFromBoneId: 'SocketId' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { SelectedSocket: 0 } in Contact.<br/>
		/// </remarks>
		ISocketId AimingFromBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingBoneTransformForGamestates: 'TransformProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ITransformProvider? AimingBoneTransformForGamestates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAimingBoneForGamestates: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool UseAimingBoneForGamestates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BehemothTurretTargeting: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool BehemothTurretTargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
