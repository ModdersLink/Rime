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
	/// CharacterStateOwnerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateOwnerData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RootController: 'CharacterStateRootControllerData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateRootControllerData? RootController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedChannels: 'ChannelSetData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IChannelSetData? IncludedChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllControllerDatas: 'CharacterStateBaseControllerData[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateBaseControllerData?> AllControllerDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerGroups: 'CharacterStateControllerGroup[]' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IList<ICharacterStateControllerGroup> ControllerGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PublicChannelMapping: 'CharacterStatePublicChannelMappingTable' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { BoolChannelMappings: null, IntChannelMappings: null, FloatChannelMappings: null, Vec3ChannelMappings: null, TransformChannelMappings: null } in Casablanca, Incom, Walrus, { TransformInfos: { Channels: null, ChannelHashes: null, LayoutInfo: null }, Vec3Infos: { Channels: null, ChannelHashes: null, LayoutInfo: null }, BoolInfos: { Channels: null, ChannelHashes: null, LayoutInfo: null }, IntInfos: { Channels: null, ChannelHashes: null, LayoutInfo: null }, FloatInfos: { Channels: null, ChannelHashes: null, LayoutInfo: null } } in Kingston.<br/>
		/// </remarks>
		ICharacterStatePublicChannelMappingTable PublicChannelMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicAvoidance: 'CharacterStateDynamicAvoidanceData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ICharacterStateDynamicAvoidanceData? DynamicAvoidance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyDataPointer: 'AntRef' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef ProxyDataPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachedProxyDataPointer: 'AntRef' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef AttachedProxyDataPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Animatable: 'AntRef' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef Animatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SceneOpMatrix: 'AntRef' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef SceneOpMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerSoftLimitSize: 'Int32' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 10 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		int ControllerSoftLimitSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommonPhysicsChannels: 'CommonPhysicsChannels' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { TransformChannel: null } in Casablanca, { AngularVelocityChannel: { PrivateChannel: null }, TransformChannel: { PrivateChannel: null }, LinearVelocityChannel: { PrivateChannel: null } } in Kingston.<br/>
		/// </remarks>
		ICommonPhysicsChannels CommonPhysicsChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsStateMappings: 'FBCharacterStateType[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<FBCharacterStateType> PhysicsStateMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncludedChannelOverrides: 'ChannelSetData[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IChannelSetData?> IncludedChannelOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BitsNeededForControllerIndex: 'Int32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Kingston.<br/>
		/// </remarks>
		int BitsNeededForControllerIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
