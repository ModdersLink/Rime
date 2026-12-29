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
	/// BFDrivenRagdollComponentData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IBFDrivenRagdollComponentData :
		IEACharacterPhysicsComponentData,
		IDrivenRagdollComponentData
	{
		/// <summary>
		/// The type of BFDrivenRagdollComponentData.CharacterDeadAndSettledChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// IBoolChannelData?: 'BoolChannelData' from Casablanca.<br/>
		/// ICharacterStatePublicBoolChannelData?: 'CharacterStatePublicBoolChannelData' from Kingston.<br/>
		/// </remarks>
		public union CharacterDeadAndSettledChannelUnion(IBoolChannelData?, ICharacterStatePublicBoolChannelData?);

		/// <remarks>
		/// BFDrivenRagdollBinding: 'BFDrivenRagdollComponentBinding' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier, Tunguska.<br/>
		/// Default: { RagdollBlendValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlendEarlyValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollIsSettled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollDoNotSettle: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollMode: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { RagdollLod: { AssetRef: null }, RagdollState: { AssetRef: null }, RagdollMode: { AssetRef: null } } in Glacier, { RagdollMode: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollDoNotSettle: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollBlendValue: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollBlendEarlyValue: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, RagdollIsSettled: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston, { RagdollBlendValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollBlendEarlyValue: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, RagdollOnBack: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Tunguska.<br/>
		/// </remarks>
		IBFDrivenRagdollComponentBinding BFDrivenRagdollBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxImpulse: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1000.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float MaxImpulse
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseLifetime: 'UInt32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 10 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		uint ImpulseLifetime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettleMomentum: 'Float32' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: 1.0 in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		float SettleMomentum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingDistanceForOutputs: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 30.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float CullingDistanceForOutputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpeedThresholdForOutputs: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.5 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float SpeedThresholdForOutputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterDeadAndSettledChannel: 'BoolChannelData' in Casablanca, 'CharacterStatePublicBoolChannelData' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		CharacterDeadAndSettledChannelUnion CharacterDeadAndSettledChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint HipsBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpineBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 2 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint SpineBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftArmBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 3 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftArmBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftForeArmBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 4 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftForeArmBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftHandBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 5 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftHandBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 6 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint HeadBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightArmBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 7 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightArmBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightForeArmBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 8 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightForeArmBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightHandBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 9 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightHandBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftUpLegBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 10 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftUpLegBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftLegBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 11 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftLegBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LeftFootBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 12 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint LeftFootBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightUpLegBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 13 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightUpLegBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightLegBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 14 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightLegBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RightFootBodyIndex: 'UInt32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 15 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		uint RightFootBodyIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinContactSpeed: 'Float32' in Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Tunguska.<br/>
		/// Default: 0.0 in Tunguska.<br/>
		/// </remarks>
		float MinContactSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
