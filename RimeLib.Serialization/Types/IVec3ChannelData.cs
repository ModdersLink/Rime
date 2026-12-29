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
	/// Vec3ChannelData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVec3ChannelData :
		IChannelData
	{
		/// <summary>
		/// The type of Vec3ChannelData.AntVec, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntRef: 'AntRef' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IAsset?: 'Asset' from Glacier.<br/>
		/// </remarks>
		public union AntVecUnion(IAntRef, IAsset?);

		/// <remarks>
		/// AntVec: 'AntRef' in Casablanca, Incom, Kingston, Walrus, 'Asset' in Glacier.<br/>
		/// Flags: Blittable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Incom, Walrus, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		AntVecUnion AntVec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'Vec3' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Casablanca, Incom, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkQuantization: 'Vec3NetworkQuantization' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } } in Casablanca, { MinValue: { X: -8000.0, Y: -8000.0, Z: -8000.0 }, _field_0x041b374e: { X: 0.0, Y: 0.0, Z: 0.0 }, MaxValue: { X: 8000.0, Y: 8000.0, Z: 8000.0 }, Scale: { X: 100.0, Y: 100.0, Z: 100.0 }, BitsNeededForFullChange: { Z: 8, w: 8, X: 8, Y: 8 }, QuantizedWrites: false } in Glacier, { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 } } in Incom, Walrus, { ZQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, XQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, YQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } } in Kingston.<br/>
		/// </remarks>
		IVec3NetworkQuantization NetworkQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizationScaleCorrectionOverride: 'Vec3QuantizationScaleOverride' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3QuantizationScaleOverride? QuantizationScaleCorrectionOverride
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
		/// AntMirrorMode: 'ChannelTransformMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ChannelTransformMode AntMirrorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachInfo: 'AttachChannelInfo' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { LastPlatformTransform: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AttachToChannel: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } }, AttachToObject: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } } in Glacier, { LastPlatformTransform: { PrivateChannel: null }, AttachToChannel: null, AttachToObject: { PrivateChannel: null }, _field_0x064ee087: { PrivateChannel: null } } in Kingston.<br/>
		/// </remarks>
		IAttachChannelInfo AttachInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentChannel: 'PublicTransformChannelRef' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, none in Kingston.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		IPublicTransformChannelRef ParentChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDirectionalVector: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool IsDirectionalVector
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
