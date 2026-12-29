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
	/// TransformNetworkInfo, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ITransformNetworkInfo
	{
		/// <remarks>
		/// ChannelQuantizations: 'TransformNetworkQuantization[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ITransformNetworkQuantization> ChannelQuantizations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BucketMasks: 'UInt8[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<byte> BucketMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizationIndices: 'Int32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> QuantizationIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
