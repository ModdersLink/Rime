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
	/// IntChannelData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IIntChannelData :
		IChannelData
	{
		/// <summary>
		/// The type of IntChannelData.AntInt, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntRef: 'AntRef' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IAsset?: 'Asset' from Glacier.<br/>
		/// </remarks>
		public union AntIntUnion(IAntRef, IAsset?);

		/// <remarks>
		/// AntInt: 'AntRef' in Casablanca, Incom, Kingston, Walrus, 'Asset' in Glacier.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		AntIntUnion AntInt
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkQuantization: 'IntNetworkQuantization' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { LowerLimit: 0, UpperLimit: 255, BitsNeededForFullChange: 8 } in Casablanca, { BitsNeededForFullChange: 8, MinValue: 0, MaxValue: 255 } in Glacier, { LowerLimit: 0, UpperLimit: 255 } in Incom, Walrus, { BitsNeededForFullChange: 8, LowerLimit: 0, UpperLimit: 255 } in Kingston.<br/>
		/// </remarks>
		IIntNetworkQuantization NetworkQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LatencyCompensateTagFrames: 'Int32' in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int LatencyCompensateTagFrames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InterpolationSettings: 'InterpolationSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { DistanceSignificanceThreshold: 2, interpolationEnabled: true, InterpolateBasedOnDistance: false } in Glacier.<br/>
		/// </remarks>
		new IInterpolationSettings InterpolationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Incom.<br/>
		/// Flags: LayoutImmutable in Incom.<br/>
		/// Default: "" in Incom.<br/>
		/// </remarks>
		new string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
