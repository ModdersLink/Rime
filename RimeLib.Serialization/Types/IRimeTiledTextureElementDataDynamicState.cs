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
	/// RimeTiledTextureElementDataDynamicState, declared in Excalibur, Morrison, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Morrison, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IRimeTiledTextureElementDataDynamicState
	{
		/// <summary>
		/// The type of RimeTiledTextureElementDataDynamicState.BaseLayoutData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeBaseLayoutData: 'RimeBaseLayoutData' from Excalibur, Morrison.<br/>
		/// IRimeElementBaseLayoutData: 'RimeElementBaseLayoutData' from Roboto.<br/>
		/// </remarks>
		public union BaseLayoutDataUnion(IRimeBaseLayoutData, IRimeElementBaseLayoutData);

		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Excalibur, Morrison, 'RimeElementBaseLayoutData' in Roboto.<br/>
		/// Flags: none in Excalibur, Morrison, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AuthoredWidth: 0.0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorBottom: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, OffsetTop: 0.0, FieldFlagTeleported0: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, AlphaHandle: null, TransformHandle: null, LayoutInfoHandle: null } in Excalibur, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Right: 0, Left: 0, Bottom: 0, Top: 0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AnchorRight: 0.0, BlendMode: 0, AnchorBottom: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, FieldFlagTeleported0: 0, OffsetBottom: 0.0, OffsetLeft: 0.0, AnchorLeft: 0.0, AuthoredHeight: 0.0, OffsetTop: 0.0, AuthoredWidth: 0.0, FitHeightToContent: false, FitWidthToContent: false, Visible: true, ScreenSpacePivotHandle: null, LayoutConstrainedHandle: null, LayoutInfoHandle: null, AlphaHandle: null, TransformHandle: null } in Morrison, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, OffsetTop: 0.0, AnchorBottom: 0.0, AnchorLeft: 0.0, BlendMode: 0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, OffsetRight: 0.0, AuthoredWidth: 0.0, OffsetLeft: 0.0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, HasRtlAlternativeLayoutData: false, FitHeightToContent: false, Visible: true, FitWidthToContent: false } in Roboto.<br/>
		/// </remarks>
		BaseLayoutDataUnion BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameter: 'Vec4' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IVec4 ShaderParameter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullingRectangle: 'Vec4' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		IVec4 CullingRectangle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TiledTextureAsset: 'UITiledTextureAsset' in Excalibur, Morrison.<br/>
		/// Flags: none in Excalibur, Morrison.<br/>
		/// </remarks>
		IUITiledTextureAsset? TiledTextureAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MipMapLevelOverride: 'Int32' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: 3 in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		int MipMapLevelOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Excalibur, Morrison, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Morrison, Roboto.<br/>
		/// Default: 0 in Excalibur, Morrison, Roboto.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
