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
	/// RimeLabelElementDataDynamicState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeLabelElementDataDynamicState
	{
		/// <summary>
		/// The type of RimeLabelElementDataDynamicState.BaseLayoutData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeBaseLayoutData: 'RimeBaseLayoutData' from Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// IRimeElementBaseLayoutData: 'RimeElementBaseLayoutData' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union BaseLayoutDataUnion(IRimeBaseLayoutData, IRimeElementBaseLayoutData);

		/// <summary>
		/// The type of RimeLabelElementDataDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// uint: 'UInt32' from Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// ushort: 'UInt16' from Excalibur, Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(uint, ushort);

		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, 'RimeElementBaseLayoutData' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable in Beyond, Glacier, Kingston, Talladega, none in Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AuthoredWidth: 0.0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorBottom: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, OffsetTop: 0.0, AlphaHandleId: 0, TransformHandleId: 0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true } in Beyond, Talladega, { Transform: { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Right: 0, top: 0, bottom: 0, Left: 0 }, _field_0xb931a04c: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, _field_0x80f935a8: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { x: 0.0, y: 0.0 }, SizingWeight: { x: 1.0, y: 1.0 }, _field_0x666ae368: 0.0, _field_0xae426db6: 0.0, _field_0xac0c2cb3: 0.0, _field_0xf32425f6: 0.0, _field_0x68e8947f: 0.0, _field_0x38da4f5f: 0.0, _field_0x43ef5413: 0.0, _field_0x4b14f2f2: 0.0, BlendMode: 0, _field_0x43abc5ee: 0.0, _field_0x573b1b5d: 0.0, FieldFlagTeleported0: 0, _field_0x7765e76a: false, _field_0xec5afc1b: false, Visible: true, _field_0x88133c32: null, _field_0x5bce9138: null, _field_0x756287e3: null, _field_0x9081357f: null, _field_0x260318c2: null } in Dingo, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Right: 0, Bottom: 0, Top: 0, Left: 0 }, WidthConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, HeightConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { X: 0.0, Y: 0.0 }, SizingWeight: { X: 1.0, Y: 1.0 }, OffsetBottom: 0.0, AnchorBottom: 0.0, AnchorRight: 0.0, OffsetTop: 0.0, BlendMode: 0, AuthoredHeight: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorLeft: 0.0, FieldFlagTeleported0: 0, AnchorTop: 0.0, AuthoredWidth: 0.0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, LayoutInfoHandle: null, TransformHandle: null, AlphaHandle: null, LayoutConstrainedHandle: null, ScreenSpacePivotHandle: null } in Dingo_1.0.32.5, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AuthoredWidth: 0.0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorBottom: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, OffsetTop: 0.0, FieldFlagTeleported0: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, AlphaHandle: null, TransformHandle: null, LayoutInfoHandle: null } in Excalibur, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, HeightConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, WidthConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { x: 0.0, y: 0.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AnchorRight: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, AuthoredWidth: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, AnchorBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, AnchorLeft: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false, LayoutConstrainedHandle: null, TransformHandle: null, AlphaHandle: null, ScreenSpacePivotHandle: null, LayoutInfoHandle: null } in FC25, Madden25, Madden26, { Transform: { right: { x: 0.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, HeightConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, WidthConstraint: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } }, SizingPivot: { x: 0.0, y: 0.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AnchorRight: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, AuthoredWidth: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, AnchorBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, AnchorLeft: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false, LayoutConstrainedHandle: null, TransformHandle: null, AlphaHandle: null, ScreenSpacePivotHandle: null, LayoutInfoHandle: null } in FC26, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Bottom: 0, Left: 0, Top: 0, Right: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, AnchorBottom: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, OffsetRight: 0.0, AnchorTop: 0.0, AnchorLeft: 0.0, FieldFlagTeleported0: 0, AuthoredWidth: 0.0, OffsetLeft: 0.0, AnchorRight: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false } in Glacier, { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, BlendMode: 0, AnchorBottom: 0.0, OffsetTop: 0.0, AnchorLeft: 0.0, OffsetRight: 0.0, OffsetLeft: 0.0, AuthoredWidth: 0.0, AnchorRight: 0.0, AuthoredHeight: 0.0, AnchorTop: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, Visible: true, FitHeightToContent: false, FitWidthToContent: false } in Kingston, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Right: 0, Left: 0, Bottom: 0, Top: 0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AnchorRight: 0.0, BlendMode: 0, AnchorBottom: 0.0, OffsetRight: 0.0, AnchorTop: 0.0, FieldFlagTeleported0: 0, OffsetBottom: 0.0, OffsetLeft: 0.0, AnchorLeft: 0.0, AuthoredHeight: 0.0, OffsetTop: 0.0, AuthoredWidth: 0.0, FitHeightToContent: false, FitWidthToContent: false, Visible: true, ScreenSpacePivotHandle: null, LayoutConstrainedHandle: null, LayoutInfoHandle: null, AlphaHandle: null, TransformHandle: null } in Morrison, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AlternativeSizingWeight: { x: 1.0, y: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AlternativeSizingPivot: { x: 0.0, y: 0.0 }, OffsetRight: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, AlternativeAnchorLeft: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetTop: 0.0, AlternativeOffsetLeft: 0.0, AnchorBottom: 0.0, AlternativeOffsetRight: 0.0, AnchorTop: 0.0, AlternativeAnchorBottom: 0.0, OffsetLeft: 0.0, AlternativeOffsetTop: 0.0, AuthoredWidth: 0.0, AlternativeAnchorTop: 0.0, AlternativeAnchorRight: 0.0, AlternativeOffsetBottom: 0.0, FieldFlagTeleported0: 0, LayoutInfoHandleId: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, HasAlternativeLayoutData: false } in PVZGW3, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, OffsetTop: 0.0, AnchorBottom: 0.0, AnchorLeft: 0.0, BlendMode: 0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, OffsetRight: 0.0, AuthoredWidth: 0.0, OffsetLeft: 0.0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, HasRtlAlternativeLayoutData: false, FitHeightToContent: false, Visible: true, FitWidthToContent: false } in Roboto.<br/>
		/// </remarks>
		BaseLayoutDataUnion BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextColor: 'Vec4' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Madden26, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec4 TextColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextOverflowSettingsAsset: 'RimeTextOverflowSettingsAsset' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IRimeTextOverflowSettingsAsset? TextOverflowSettingsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontStyle: 'RimeFontStyle' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IRimeFontStyle? FontStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Text: 'CString' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "" in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		string Text
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FontEffect: 'RimeFontEffect' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IRimeFontEffect? FontEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewScrollPosition: 'Vec2' in Beyond.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Beyond.<br/>
		/// </remarks>
		IVec2 NewScrollPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison, 'UInt16' in Excalibur, Kingston, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointSize: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		float PointSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextOverflowFallbackMode: 'RimeTextOverflowMode' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RimeTextOverflowMode TextOverflowFallbackMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextOverflowMode: 'RimeTextOverflowMode' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RimeTextOverflowMode TextOverflowMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalAlignment: 'RimeHorizontalTextAlignment' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		RimeHorizontalTextAlignment HorizontalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceRefreshTextCounter: 'Int32' in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Morrison, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		int ForceRefreshTextCounter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalAlignment: 'RimeVerticalTextAlignment' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 3 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		RimeVerticalTextAlignment VerticalAlignment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollPositionReverseHandleId: 'UInt16' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ushort ScrollPositionReverseHandleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollableElementReverseHandleId: 'UInt16' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		ushort ScrollableElementReverseHandleId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableScrolling: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool EnableScrolling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParseMarkup: 'Boolean' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Roboto, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Roboto, Talladega.<br/>
		/// </remarks>
		bool ParseMarkup
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WordWrap: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool WordWrap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLocaleDirection: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, PVZGW3, Roboto, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Talladega, false in Roboto.<br/>
		/// </remarks>
		bool UseLocaleDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextSizeHandle: 'RimeReverseHandle' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IRimeReverseHandle TextSizeHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7d969420: 'RimeTextMarkupParsedBlock[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<IRimeTextMarkupParsedBlock> _field_0x7d969420
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxCharactersCount: 'UInt32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		uint MaxCharactersCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Language: 'LanguageFormat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 26 in Dingo, 25 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		LanguageFormat Language
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x40949cb7: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x40949cb7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProcessingMode: 'RimeTextProcessingMode' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		RimeTextProcessingMode ProcessingMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd275cd82: 'RimeTextOverflowMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		RimeTextOverflowMode _field_0xd275cd82
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LetterSpacing: 'Float32' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0.0 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		float LetterSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2c54c09a: 'UInt32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		uint _field_0x2c54c09a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalTrim: 'RimeVerticalTextTrim' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		RimeVerticalTextTrim VerticalTrim
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xbbd2f794: 'RimeTextOverflowMode' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 0 in Dingo.<br/>
		/// </remarks>
		RimeTextOverflowMode _field_0xbbd2f794
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasRawTextConnection: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool HasRawTextConnection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToPixel: 'Boolean' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26, Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		bool SnapToPixel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderCounterHandle: 'RimeReverseHandle' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IRimeReverseHandle RenderCounterHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9d660f14: 'RimeTextMarkupParsedBlock[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IRimeTextMarkupParsedBlock> _field_0x9d660f14
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x965713a4: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0x965713a4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xd35a5499: 'UInt32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint _field_0xd35a5499
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'RimeDataHandle[]' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IRimeDataHandle> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextResolution: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 1.0 in PVZGW3.<br/>
		/// </remarks>
		float TextResolution
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipToRect: 'Boolean' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto, Talladega.<br/>
		/// Default: false in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		bool ClipToRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AutoScrollTextSettingsAsset: 'RimeAutoScrollTextSettingsAsset' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeAutoScrollTextSettingsAsset? AutoScrollTextSettingsAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextFit: 'RimeTextFit' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		RimeTextFit TextFit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
