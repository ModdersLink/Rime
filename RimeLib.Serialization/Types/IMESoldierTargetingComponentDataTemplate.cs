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
	/// MESoldierTargetingComponentDataTemplate, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMESoldierTargetingComponentDataTemplate :
		ITemplate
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
		/// HasSoldierTargetingBinding: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasSoldierTargetingBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAimingFromBoneId: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasAimingFromBoneId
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
		/// HasUseAimingBoneForGamestates: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasUseAimingBoneForGamestates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasAimingBoneTransformForGamestates: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasAimingBoneTransformForGamestates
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

		/// <remarks>
		/// HasBehemothTurretTargeting: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool HasBehemothTurretTargeting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
