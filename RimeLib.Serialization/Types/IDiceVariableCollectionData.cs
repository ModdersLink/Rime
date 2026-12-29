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
	/// DiceVariableCollectionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceVariableCollectionData :
		IDataContainer
	{
		/// <remarks>
		/// Channels: 'ChannelCollectionData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { PresentationChannels: { ResetEveryFrame: { Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketValues: null, BucketMasks: null } }, CorrectionNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { FloatBucketAccumulate: null, BoolBucketValues: null, IntChannelValues: null, Vec3ChannelValues: null, TransformBucketAccumulate: null, Vec3BucketAccumulate: null, IntBucketAccumulate: null, FloatChannelValues: null, TransformChannelValues: null }, ChannelInterpolationInfo: { IntBucketMasks: null, TransformBucketMasks: null, BoolBucketMasks: null, Vec3BucketMasks: null, FloatBucketMasks: null, AreFloatsUsed: false, AreVec3sUsed: false, AreBoolsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreAnyUsed: false }, IntChannels: null, TransformChannels: null, BoolChannels: null, DistanceBasedChannelInterpolationInfos: null, Vec3Channels: null, FloatChannels: null }, SimulationSyncedChannels: { ResetEveryFrame: { Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketValues: null, BucketMasks: null } }, CorrectionNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { FloatBucketAccumulate: null, BoolBucketValues: null, IntChannelValues: null, Vec3ChannelValues: null, TransformBucketAccumulate: null, Vec3BucketAccumulate: null, IntBucketAccumulate: null, FloatChannelValues: null, TransformChannelValues: null }, ChannelInterpolationInfo: { IntBucketMasks: null, TransformBucketMasks: null, BoolBucketMasks: null, Vec3BucketMasks: null, FloatBucketMasks: null, AreFloatsUsed: false, AreVec3sUsed: false, AreBoolsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreAnyUsed: false }, IntChannels: null, TransformChannels: null, BoolChannels: null, DistanceBasedChannelInterpolationInfos: null, Vec3Channels: null, FloatChannels: null }, SimulationChannels: { ResetEveryFrame: { Vec3s: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Transforms: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Ints: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Floats: { ChannelValues: null, BucketMasks: null, ChannelIndices: null }, Bools: { BucketValues: null, BucketMasks: null } }, CorrectionNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, ReplicationNetworkInfo: { Vec3Infos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, TransformInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, IntInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, FloatInfos: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null }, BoolBucketMasks: null }, DefaultValues: { FloatBucketAccumulate: null, BoolBucketValues: null, IntChannelValues: null, Vec3ChannelValues: null, TransformBucketAccumulate: null, Vec3BucketAccumulate: null, IntBucketAccumulate: null, FloatChannelValues: null, TransformChannelValues: null }, ChannelInterpolationInfo: { IntBucketMasks: null, TransformBucketMasks: null, BoolBucketMasks: null, Vec3BucketMasks: null, FloatBucketMasks: null, AreFloatsUsed: false, AreVec3sUsed: false, AreBoolsUsed: false, AreTransformsUsed: false, AreIntsUsed: false, AreAnyUsed: false }, IntChannels: null, TransformChannels: null, BoolChannels: null, DistanceBasedChannelInterpolationInfos: null, Vec3Channels: null, FloatChannels: null } } in Glacier.<br/>
		/// </remarks>
		IChannelCollectionData Channels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChannelMemoryInfo: 'ChannelMemoryInfo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { PresentationMemoryLayout: { MirroredBoolsBitset: null, _field_0x56afeb21: null, DefaultBoolsBitset: null, _field_0x5072ec83: null, FloatsStart: 0, ActiveVec3sStart: 0, MirroredBoolsCount: 0, Vec3sCount: 0, BoolsStart: 0, ActiveTransformsStart: 0, TransformsCount: 0, IntsStart: 0, ActiveBoolsStart: 0, FloatsCount: 0, MirroredTransformsCount: 0, Vec3sStart: 0, TransformsStart: 0, ActiveFloatsStart: 0, MirroredFloatsCount: 0, MirroredIntsCount: 0, BoolsCount: 0, MirroredVec3sCount: 0, ActiveIntsStart: 0, IntsCount: 0 }, SimulationSyncedMemoryLayout: { MirroredBoolsBitset: null, _field_0x56afeb21: null, DefaultBoolsBitset: null, _field_0x5072ec83: null, FloatsStart: 0, ActiveVec3sStart: 0, MirroredBoolsCount: 0, Vec3sCount: 0, BoolsStart: 0, ActiveTransformsStart: 0, TransformsCount: 0, IntsStart: 0, ActiveBoolsStart: 0, FloatsCount: 0, MirroredTransformsCount: 0, Vec3sStart: 0, TransformsStart: 0, ActiveFloatsStart: 0, MirroredFloatsCount: 0, MirroredIntsCount: 0, BoolsCount: 0, MirroredVec3sCount: 0, ActiveIntsStart: 0, IntsCount: 0 }, SimulationMemoryLayout: { MirroredBoolsBitset: null, _field_0x56afeb21: null, DefaultBoolsBitset: null, _field_0x5072ec83: null, FloatsStart: 0, ActiveVec3sStart: 0, MirroredBoolsCount: 0, Vec3sCount: 0, BoolsStart: 0, ActiveTransformsStart: 0, TransformsCount: 0, IntsStart: 0, ActiveBoolsStart: 0, FloatsCount: 0, MirroredTransformsCount: 0, Vec3sStart: 0, TransformsStart: 0, ActiveFloatsStart: 0, MirroredFloatsCount: 0, MirroredIntsCount: 0, BoolsCount: 0, MirroredVec3sCount: 0, ActiveIntsStart: 0, IntsCount: 0 } } in Glacier.<br/>
		/// </remarks>
		IChannelMemoryInfo ChannelMemoryInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PublicChannelMapping: 'MotionMachinePublicChannelMappingTable' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Vec3Infos: { Channels: null, ChannelHashes: null }, BoolInfos: { Channels: null, ChannelHashes: null }, TransformInfos: { Channels: null, ChannelHashes: null }, IntInfos: { Channels: null, ChannelHashes: null }, FloatInfos: { Channels: null, ChannelHashes: null } } in Glacier.<br/>
		/// </remarks>
		IMotionMachinePublicChannelMappingTable PublicChannelMapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Glacier.<br/>
		/// Flags: Homogeneous in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'UInt8' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		byte Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
