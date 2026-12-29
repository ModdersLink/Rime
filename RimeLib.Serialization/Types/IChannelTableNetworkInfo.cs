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
	/// ChannelTableNetworkInfo, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IChannelTableNetworkInfo
	{
		/// <remarks>
		/// BoolBucketMasks: 'UInt8[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<byte> BoolBucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntBucketMasks: 'UInt8[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<byte> IntBucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatBucketMasks: 'UInt8[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<byte> FloatBucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3BucketMasks: 'UInt8[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<byte> Vec3BucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformBucketMasks: 'UInt8[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<byte> TransformBucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntQuantizationIndices: 'Int32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<int> IntQuantizationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntChannelQuantizations: 'IntNetworkQuantization[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IIntNetworkQuantization> IntChannelQuantizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatQuantizationIndices: 'Int32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<int> FloatQuantizationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatChannelQuantizations: 'FloatNetworkQuantization[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IFloatNetworkQuantization> FloatChannelQuantizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3QuantizationIndices: 'Int32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<int> Vec3QuantizationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3ChannelQuantizations: 'Vec3NetworkQuantization[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IVec3NetworkQuantization> Vec3ChannelQuantizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformQuantizationIndices: 'Int32[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<int> TransformQuantizationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformChannelQuantizations: 'TransformNetworkQuantization[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<ITransformNetworkQuantization> TransformChannelQuantizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec3Infos: 'Vec3NetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3NetworkInfo Vec3Infos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformInfos: 'TransformNetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null } in Glacier, Kingston.<br/>
		/// </remarks>
		ITransformNetworkInfo TransformInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntInfos: 'IntNetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IIntNetworkInfo IntInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatInfos: 'FloatNetworkInfo' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { ChannelQuantizations: null, BucketMasks: null, QuantizationIndices: null } in Glacier, Kingston.<br/>
		/// </remarks>
		IFloatNetworkInfo FloatInfos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
