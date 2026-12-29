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
	/// MotionMachineConfigurationData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineConfigurationData :
		IDiceVariableConfigurationData
	{
		/// <remarks>
		/// IncludedChannelOverrides: 'ChannelSetData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IChannelSetData?> IncludedChannelOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalStateSlotDefaults: 'MotionMachineExternalStateData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineExternalStateData?> ExternalStateSlotDefaults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animatable: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsStateMappings: 'FBCharacterStateType[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<FBCharacterStateType> PhysicsStateMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootController: 'MotionMachineRootControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineRootControllerData? RootController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SceneOpMatrix: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef SceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseModifications: 'ImpulseModifierSettings' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IImpulseModifierSettings? ImpulseModifications
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedChannels: 'ChannelSetData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IChannelSetData? IncludedChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0d0d6a93: '_type_0x0d0d6a93' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		I_type_0x0d0d6a93? _field_0x0d0d6a93
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAvoidance: 'MotionMachineDynamicAvoidanceData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IMotionMachineDynamicAvoidanceData? DynamicAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllControllerDatas: 'MotionMachineBaseControllerData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineBaseControllerData?> AllControllerDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerGroups: 'MotionMachineControllerGroup[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineControllerGroup> ControllerGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachedProxyDataPointer: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef AttachedProxyDataPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyDataPointer: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef ProxyDataPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateSettings: 'UpdateSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { UpdateFrequency: 0, _field_0x0664f28e: true } in Glacier.<br/>
		/// </remarks>
		IUpdateSettings UpdateSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitsNeededForControllerIndex: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		int BitsNeededForControllerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerSoftLimitSize: 'Int32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10 in Glacier.<br/>
		/// </remarks>
		int ControllerSoftLimitSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonPhysicsChannels: 'CommonPhysicsChannels' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { AngularVelocityChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, TransformChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, LinearAccelerationChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, LinearVelocityChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, hasVelocityChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } } in Glacier.<br/>
		/// </remarks>
		ICommonPhysicsChannels CommonPhysicsChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonAnimationChannels: 'CommonAnimationChannels' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { InCinematicChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AITrajectoryChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, ConnectJointChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } } in Glacier.<br/>
		/// </remarks>
		ICommonAnimationChannels CommonAnimationChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleExitSlot: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte VehicleExitSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleEnterSlot: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte VehicleEnterSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbc4a3e44: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte _field_0xbc4a3e44
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalStateMainSlot: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte ExternalStateMainSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalStateMainNextSlot: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte ExternalStateMainNextSlot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
