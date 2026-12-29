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
	/// BFUIHardwareIconElementDataDynamicState, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIHardwareIconElementDataDynamicState
	{
		/// <summary>
		/// The type of BFUIHardwareIconElementDataDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Glacier.<br/>
		/// ushort: 'UInt16' from Kingston.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, ushort);

		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Kingston.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Bottom: 0, Left: 0, Top: 0, Right: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, AnchorBottom: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, OffsetRight: 0.0, AnchorTop: 0.0, AnchorLeft: 0.0, FieldFlagTeleported0: 0, AuthoredWidth: 0.0, OffsetLeft: 0.0, AnchorRight: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false } in Glacier, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, BlendMode: 0, AnchorBottom: 0.0, OffsetTop: 0.0, AnchorLeft: 0.0, OffsetRight: 0.0, OffsetLeft: 0.0, AuthoredWidth: 0.0, AnchorRight: 0.0, AuthoredHeight: 0.0, AnchorTop: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, Visible: true, FitHeightToContent: false, FitWidthToContent: false } in Kingston.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureSettings: 'BFUIHardwareIconTextureSettings' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { ShaderParams: { FillColor: { X: 0.0, Y: 0.0, Z: 0.0 }, LineColor: { X: 0.0, Y: 0.0, Z: 0.0 }, LineThickness: 1.0, FillAlpha: 1.0, LinesVisible: true }, UvRect: { X: 0.0, Y: 0.0, Z: 1.0, w: 1.0 }, originalSize: { X: 0.0, Y: 0.0 }, Offset: { X: 0.0, Y: 0.0 }, TextureIndex: 0, cropped: false } in Glacier.<br/>
		/// </remarks>
		IBFUIHardwareIconTextureSettings TextureSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineColor: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 OutlineColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Texture: 'TextureBaseAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITextureBaseAsset? Texture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimation: 'RimeFlipbookTextureAsset' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IRimeFlipbookTextureAsset? LoadingAnimation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfeb1c1de: 'RimeEdgeSizes' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Glacier.<br/>
		/// </remarks>
		IRimeEdgeSizes _field_0xfeb1c1de
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimationSize: 'Vec2' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec2 LoadingAnimationSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResizeAndAlignBehavior: 'HardwareIconResizeAndAlignBehavior' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		HardwareIconResizeAndAlignBehavior ResizeAndAlignBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Glacier, 'UInt16' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutlineThickness: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float OutlineThickness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'RimeHorizontalContentAlignment' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeHorizontalContentAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CropAxis: 'HardwareIconCropAxis' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		HardwareIconCropAxis CropAxis
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimationBlendMode: 'RimeBlendMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeBlendMode LoadingAnimationBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResizeMode: 'RimeTextureResizeMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeTextureResizeMode ResizeMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LineThicknessMode: 'DistanceFieldLineThicknessMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		DistanceFieldLineThicknessMode LineThicknessMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'RimeVerticalContentAlignment' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		RimeVerticalContentAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipToBounds: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool ClipToBounds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// outlineVisible: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool outlineVisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimationUseDifferentBlendMode: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool LoadingAnimationUseDifferentBlendMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc16dedcc: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xc16dedcc
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingAnimationRandomStart: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool LoadingAnimationRandomStart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Textures: 'TextureBaseAsset[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ITextureBaseAsset?> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0af4e5c3: 'TextureBaseAsset' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITextureBaseAsset? _field_0x0af4e5c3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x47fdd8af: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x47fdd8af
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
