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
	/// TransformChannelData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ITransformChannelData :
		IChannelData
	{
		/// <summary>
		/// The type of TransformChannelData.DefaultValue, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILinearTransform: 'LinearTransform' from Casablanca, Walrus.<br/>
		/// IQuatTransformStruct: 'QuatTransformStruct' from Glacier, Kingston.<br/>
		/// </remarks>
		public union DefaultValueUnion(ILinearTransform, IQuatTransformStruct);

		/// <summary>
		/// The type of TransformChannelData.AntMatrix, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntRef: 'AntRef' from Casablanca, Kingston.<br/>
		/// IAsset?: 'Asset' from Glacier.<br/>
		/// </remarks>
		public union AntMatrixUnion(IAntRef, IAsset?);

		/// <summary>
		/// The type of TransformChannelData.AntPosition, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntRef: 'AntRef' from Casablanca, Kingston.<br/>
		/// IAsset?: 'Asset' from Glacier.<br/>
		/// </remarks>
		public union AntPositionUnion(IAntRef, IAsset?);

		/// <summary>
		/// The type of TransformChannelData.ParentChannel, which differs between games.
		/// </summary>
		/// <remarks>
		/// ITransformChannelData?: 'TransformChannelData' from Casablanca, Walrus.<br/>
		/// IPublicTransformChannelRef: 'PublicTransformChannelRef' from Glacier, Kingston.<br/>
		/// </remarks>
		public union ParentChannelUnion(ITransformChannelData?, IPublicTransformChannelRef);

		/// <remarks>
		/// MirrorMode: 'TransformChannelMirrorToGameStateMode' in Casablanca, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Walrus.<br/>
		/// Default: 1 in Casablanca, Kingston, Walrus.<br/>
		/// </remarks>
		TransformChannelMirrorToGameStateMode MirrorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValue: 'LinearTransform' in Casablanca, Walrus, 'QuatTransformStruct' in Glacier, Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Walrus, { TransAndScale: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } } in Glacier, Kingston.<br/>
		/// </remarks>
		DefaultValueUnion DefaultValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntMatrix: 'AntRef' in Casablanca, Kingston, 'Asset' in Glacier.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		AntMatrixUnion AntMatrix
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntPosition: 'AntRef' in Casablanca, Kingston, 'Asset' in Glacier.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Kingston.<br/>
		/// </remarks>
		AntPositionUnion AntPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NetworkQuantization: 'TransformNetworkQuantization' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Incom, Walrus, Blittable in Glacier, Kingston.<br/>
		/// Default: { QuatScale: 50.0, TranslationQuantization: { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2, BitsNeededForFullChange: 8 } } } in Casablanca, { TranslationQuantization: { MinValue: { X: -8000.0, Y: -8000.0, Z: -8000.0 }, _field_0x041b374e: { X: 0.0, Y: 0.0, Z: 0.0 }, MaxValue: { X: 8000.0, Y: 8000.0, Z: 8000.0 }, Scale: { X: 100.0, Y: 100.0, Z: 100.0 }, BitsNeededForFullChange: { Z: 8, w: 8, X: 8, Y: 8 }, QuantizedWrites: false }, QuatQuantization: { Scale: 100.0, _field_0x041b374e: 0.0, QuatSignMatters: false }, QuantizedWrites: false } in Glacier, { TranslationQuantization: { XQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, YQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 }, ZQuant: { QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0, BitsNeededForTypicalChange: 2 } }, QuatScale: 50.0 } in Incom, Walrus, { TranslationQuantization: { ZQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, XQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 }, YQuant: { BitsNeededForFullChange: 8, BitsNeededForTypicalChange: 2, QuantizationScale: 100.0, MaxValue: 8000.0, MinValue: -8000.0 } }, QuatScale: 50.0, QuatSignMatters: false } in Kingston.<br/>
		/// </remarks>
		ITransformNetworkQuantization NetworkQuantization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointName: 'CString' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		string JointName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentChannel: 'TransformChannelData' in Casablanca, Walrus, 'PublicTransformChannelRef' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier, { PrivateChannel: null } in Kingston.<br/>
		/// </remarks>
		ParentChannelUnion ParentChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsDeltaChannel: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool IsDeltaChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccumulateDelta: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool AccumulateDelta
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// QuantizationScaleCorrectionOverride: 'TransformQuantizationScaleOverride' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITransformQuantizationScaleOverride? QuantizationScaleCorrectionOverride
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
		/// AntVec: 'AntRef' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Walrus.<br/>
		/// </remarks>
		IAntRef AntVec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AntQuat: 'AntRef' in Walrus.<br/>
		/// Flags: Blittable in Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Walrus.<br/>
		/// </remarks>
		IAntRef AntQuat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
