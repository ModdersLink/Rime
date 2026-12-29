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
	/// ChannelRealmTableData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IChannelRealmTableData
	{
		/// <remarks>
		/// ResetEveryFrame: 'ResetEveryFrameData' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketValues: null, BucketMasks: null } } in Glacier, { Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketMasks: null, BucketValues: null } } in Kingston.<br/>
		/// </remarks>
		IResetEveryFrameData ResetEveryFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CorrectionNetworkInfo: 'ChannelTableNetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null } in Glacier, { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null } in Kingston.<br/>
		/// </remarks>
		IChannelTableNetworkInfo CorrectionNetworkInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReplicationNetworkInfo: 'ChannelTableNetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null } in Glacier, { TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null } in Kingston.<br/>
		/// </remarks>
		IChannelTableNetworkInfo ReplicationNetworkInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValues: 'ChannelTableDefaults' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { FloatBucketAccumulate: null, BoolBucketValues: null, IntChannelValues: null, Vec3ChannelValues: null, TransformBucketAccumulate: null, Vec3BucketAccumulate: null, IntBucketAccumulate: null, FloatChannelValues: null, TransformChannelValues: null } in Glacier, { Vec3BucketAccumulate: null, Vec3ChannelValues: null, BoolBucketValues: null, FloatBucketAccumulate: null, TransformChannelValues: null, TransformBucketAccumulate: null, IntChannelValues: null, FloatChannelValues: null, IntBucketAccumulate: null } in Kingston.<br/>
		/// </remarks>
		IChannelTableDefaults DefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelInterpolationInfo: 'ChannelInterpolationInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { IntBucketMasks: null, TransformBucketMasks: null, BoolBucketMasks: null, Vec3BucketMasks: null, FloatBucketMasks: null, AreFloatsUsed: false, AreVec3sUsed: false, AreBoolsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreAnyUsed: false } in Glacier, { TransformBucketMasks: null, BoolBucketMasks: null, IntBucketMasks: null, FloatBucketMasks: null, Vec3BucketMasks: null, AreVec3sUsed: false, AreAnyUsed: false, AreFloatsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreBoolsUsed: false } in Kingston.<br/>
		/// </remarks>
		IChannelInterpolationInfo ChannelInterpolationInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannels: 'IntChannelData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IIntChannelData?> IntChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChannels: 'TransformChannelData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITransformChannelData?> TransformChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BoolChannels: 'BoolChannelData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IBoolChannelData?> BoolChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DistanceBasedChannelInterpolationInfos: 'ChannelInterpolationInfo[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IChannelInterpolationInfo> DistanceBasedChannelInterpolationInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3Channels: 'Vec3ChannelData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IVec3ChannelData?> Vec3Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannels: 'FloatChannelData[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IFloatChannelData?> FloatChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
