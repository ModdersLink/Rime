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
	/// CharacterStateRootControllerData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ICharacterStateRootControllerData :
		ICharacterStateBaseControllerData
	{
		/// <remarks>
		/// Channels: 'ChannelTableData' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: { BoolChannels: null, IntChannels: null, FloatChannels: null, Vec3Channels: null, TransformChannels: null, NetworkedBoolChannels: null, NetworkedIntChannels: null, NetworkedFloatChannels: null, NetworkedVec3Channels: null, NetworkedTransformChannels: null, ResetEveryFrame: { BoolBucketMasks: null, BoolBucketValues: null, NetBoolBucketMasks: null, NetBoolBucketValues: null, IntBucketMasks: null, NetIntBucketMasks: null, FloatBucketMasks: null, NetFloatBucketMasks: null, Vec3BucketMasks: null, NetVec3BucketMasks: null, TransformBucketMasks: null, NetTransformBucketMasks: null, IntChannelIndices: null, IntChannelValues: null, NetIntChannelIndices: null, NetIntChannelValues: null, FloatChannelIndices: null, FloatChannelValues: null, NetFloatChannelIndices: null, NetFloatChannelValues: null, Vec3ChannelIndices: null, Vec3ChannelValues: null, NetVec3ChannelIndices: null, NetVec3ChannelValues: null, TransformChannelIndices: null, TransformChannelValues: null, NetTransformChannelIndices: null, NetTransformChannelValues: null }, ReplicationNetworkInfo: { BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, TransformBucketMasks: null, IntQuantizationIndices: null, IntChannelQuantizations: null, FloatQuantizationIndices: null, FloatChannelQuantizations: null, Vec3QuantizationIndices: null, Vec3ChannelQuantizations: null, TransformQuantizationIndices: null, TransformChannelQuantizations: null }, CorrectionNetworkInfo: { BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, TransformBucketMasks: null, IntQuantizationIndices: null, IntChannelQuantizations: null, FloatQuantizationIndices: null, FloatChannelQuantizations: null, Vec3QuantizationIndices: null, Vec3ChannelQuantizations: null, TransformQuantizationIndices: null, TransformChannelQuantizations: null }, NetDefaultValues: { BoolBucketValues: null, IntChannelValues: null, FloatChannelValues: null, Vec3ChannelValues: null, TransformChannelValues: null, IntBucketAccumulate: null, FloatBucketAccumulate: null, Vec3BucketAccumulate: null, TransformBucketAccumulate: null }, NonNetDefaultValues: { BoolBucketValues: null, IntChannelValues: null, FloatChannelValues: null, Vec3ChannelValues: null, TransformChannelValues: null, IntBucketAccumulate: null, FloatBucketAccumulate: null, Vec3BucketAccumulate: null, TransformBucketAccumulate: null } } in Casablanca, { BoolChannels: null, IntChannels: null, FloatChannels: null, Vec3Channels: null, TransformChannels: null, NetworkedBoolChannels: null, NetworkedIntChannels: null, NetworkedFloatChannels: null, NetworkedVec3Channels: null, NetworkedTransformChannels: null, ChannelTypes: null, ChannelIndices: null } in Incom, { PresentationChannels: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null }, SimulationChannels: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null }, TemporaryChannels: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null } } in Kingston, { ResetEveryFrame: { BoolBucketMasks: null, BoolBucketValues: null, NetBoolBucketMasks: null, NetBoolBucketValues: null, IntBucketMasks: null, NetIntBucketMasks: null, FloatBucketMasks: null, NetFloatBucketMasks: null, Vec3BucketMasks: null, NetVec3BucketMasks: null, TransformBucketMasks: null, NetTransformBucketMasks: null, IntChannelIndices: null, IntChannelValues: null, NetIntChannelIndices: null, NetIntChannelValues: null, FloatChannelIndices: null, FloatChannelValues: null, NetFloatChannelIndices: null, NetFloatChannelValues: null, Vec3ChannelIndices: null, Vec3ChannelValues: null, NetVec3ChannelIndices: null, NetVec3ChannelValues: null, TransformChannelIndices: null, TransformChannelValues: null, NetTransformChannelIndices: null, NetTransformChannelValues: null }, BoolChannels: null, IntChannels: null, FloatChannels: null, Vec3Channels: null, TransformChannels: null, NetworkedBoolChannels: null, NetworkedIntChannels: null, NetworkedFloatChannels: null, NetworkedVec3Channels: null, NetworkedTransformChannels: null } in Walrus.<br/>
		/// </remarks>
		IChannelTableData Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugFilters: 'ChannelDebugFilterData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IChannelDebugFilterData> DebugFilters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootAntController: 'AntRef' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Incom, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IAntRef RootAntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PostPhysicsRootAntController: 'AntRef' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Kingston, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		IAntRef PostPhysicsRootAntController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
