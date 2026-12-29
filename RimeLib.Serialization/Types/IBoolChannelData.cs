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
	/// BoolChannelData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IBoolChannelData :
		IChannelData
	{
		/// <summary>
		/// The type of BoolChannelData.AntBool, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntRef: 'AntRef' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IAsset?: 'Asset' from Glacier.<br/>
		/// </remarks>
		public union AntBoolUnion(IAntRef, IAsset?);

		/// <remarks>
		/// AntBool: 'AntRef' in Casablanca, Incom, Kingston, Walrus, 'Asset' in Glacier.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		AntBoolUnion AntBool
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
		/// DefaultValue: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool DefaultValue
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
