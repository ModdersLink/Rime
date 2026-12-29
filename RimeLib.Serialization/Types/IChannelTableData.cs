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
	/// ChannelTableData, declared in Casablanca, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IChannelTableData
	{
		/// <remarks>
		/// BoolChannels: 'BoolChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IBoolChannelData?> BoolChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannels: 'IntChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IIntChannelData?> IntChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannels: 'FloatChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IFloatChannelData?> FloatChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3Channels: 'Vec3ChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IVec3ChannelData?> Vec3Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChannels: 'TransformChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ITransformChannelData?> TransformChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedBoolChannels: 'BoolChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IBoolChannelData?> NetworkedBoolChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedIntChannels: 'IntChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IIntChannelData?> NetworkedIntChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedFloatChannels: 'FloatChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IFloatChannelData?> NetworkedFloatChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedVec3Channels: 'Vec3ChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<IVec3ChannelData?> NetworkedVec3Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkedTransformChannels: 'TransformChannelData[]' in Casablanca, Incom, Walrus.<br/>
		/// Flags: none in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		IList<ITransformChannelData?> NetworkedTransformChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetEveryFrame: 'ResetEveryFrameData' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// Default: { BoolBucketMasks: null, BoolBucketValues: null, NetBoolBucketMasks: null, NetBoolBucketValues: null, IntBucketMasks: null, NetIntBucketMasks: null, FloatBucketMasks: null, NetFloatBucketMasks: null, Vec3BucketMasks: null, NetVec3BucketMasks: null, TransformBucketMasks: null, NetTransformBucketMasks: null, IntChannelIndices: null, IntChannelValues: null, NetIntChannelIndices: null, NetIntChannelValues: null, FloatChannelIndices: null, FloatChannelValues: null, NetFloatChannelIndices: null, NetFloatChannelValues: null, Vec3ChannelIndices: null, Vec3ChannelValues: null, NetVec3ChannelIndices: null, NetVec3ChannelValues: null, TransformChannelIndices: null, TransformChannelValues: null, NetTransformChannelIndices: null, NetTransformChannelValues: null } in Casablanca, Walrus.<br/>
		/// </remarks>
		IResetEveryFrameData ResetEveryFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicationNetworkInfo: 'ChannelTableNetworkInfo' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, TransformBucketMasks: null, IntQuantizationIndices: null, IntChannelQuantizations: null, FloatQuantizationIndices: null, FloatChannelQuantizations: null, Vec3QuantizationIndices: null, Vec3ChannelQuantizations: null, TransformQuantizationIndices: null, TransformChannelQuantizations: null } in Casablanca.<br/>
		/// </remarks>
		IChannelTableNetworkInfo ReplicationNetworkInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorrectionNetworkInfo: 'ChannelTableNetworkInfo' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, TransformBucketMasks: null, IntQuantizationIndices: null, IntChannelQuantizations: null, FloatQuantizationIndices: null, FloatChannelQuantizations: null, Vec3QuantizationIndices: null, Vec3ChannelQuantizations: null, TransformQuantizationIndices: null, TransformChannelQuantizations: null } in Casablanca.<br/>
		/// </remarks>
		IChannelTableNetworkInfo CorrectionNetworkInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetDefaultValues: 'ChannelTableDefaults' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolBucketValues: null, IntChannelValues: null, FloatChannelValues: null, Vec3ChannelValues: null, TransformChannelValues: null, IntBucketAccumulate: null, FloatBucketAccumulate: null, Vec3BucketAccumulate: null, TransformBucketAccumulate: null } in Casablanca.<br/>
		/// </remarks>
		IChannelTableDefaults NetDefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NonNetDefaultValues: 'ChannelTableDefaults' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { BoolBucketValues: null, IntChannelValues: null, FloatChannelValues: null, Vec3ChannelValues: null, TransformChannelValues: null, IntBucketAccumulate: null, FloatBucketAccumulate: null, Vec3BucketAccumulate: null, TransformBucketAccumulate: null } in Casablanca.<br/>
		/// </remarks>
		IChannelTableDefaults NonNetDefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelTypes: 'ChannelDataType[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ChannelDataType> ChannelTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelIndices: 'Int32[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<int> ChannelIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PresentationChannels: 'ChannelRealmTableData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null } in Kingston.<br/>
		/// </remarks>
		IChannelRealmTableData PresentationChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SimulationChannels: 'ChannelRealmTableData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null } in Kingston.<br/>
		/// </remarks>
		IChannelRealmTableData SimulationChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TemporaryChannels: 'ChannelRealmTableData' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { ResetEveryFrame: { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } }, CorrectionNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null }, ChannelInterpolationInfo: { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false }, TransformChannels: null, BoolChannels: null, IntChannels: null, DistanceBasedChannelInterpolationInfos: null, FloatChannels: null, Vec3Channels: null } in Kingston.<br/>
		/// </remarks>
		IChannelRealmTableData TemporaryChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
