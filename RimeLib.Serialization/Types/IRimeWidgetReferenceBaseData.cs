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
	/// RimeWidgetReferenceBaseData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
	/// Default of ReferenceObjectData.ProbeTargetDensity: 0 in Dingo, FC26, Glacier.<br/>
	/// Default of ReferenceObjectData.ScaleLightmapUVsWithInstanceSize: true in Morrison.<br/>
	/// </remarks>
	public interface IRimeWidgetReferenceBaseData :
		ILogicReferenceObjectData
	{
		/// <remarks>
		/// WidgetTransform: 'LinearTransform' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Beyond, Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { Right: { x: 1.0, y: 0.0, z: 0.0 }, Up: { x: 0.0, y: 1.0, z: 0.0 }, Forward: { x: 0.0, y: 0.0, z: 1.0 }, Trans: { x: 0.0, y: 0.0, z: 0.0 } } in Dingo, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		ILinearTransform WidgetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorValue: 'ColorListValue' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Beyond, Excalibur, FC25, FC26, Madden25, Talladega, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "" } in Dingo, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Dingo_1.0.32.5, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null } in Glacier, { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "" } in Kingston, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, SelectedColorId: "", Asset: null } in Morrison.<br/>
		/// </remarks>
		IColorListValue ColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { X: 1.0, Y: 1.0, Z: 1.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformPivot: 'Vec3' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.0 } in Beyond, Dingo, Excalibur, FC25, FC26, Madden25, Morrison, Talladega, { X: 0.5, Y: 0.5, Z: 0.0 } in Dingo_1.0.32.5, Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 TransformPivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InclusionSettings: 'RimeLayerInclusionSettings' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Default: true, Stadia: true, Osx: true, Xb1: true, Ps5: true, Xbsx: true, Nx: true, Ps4: true, Android: true, Linux: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in Beyond, Excalibur, Kingston, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Linux: true, Default: true, Xbsx: true, Android: true, Nx: true, Osx: true, Ps4: true, Xb1: true, Ps5: true, Sprout: true }, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Dingo, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Linux: true, Osx: true, Ps5: true, Nx: true, Default: true, Android: true, Xb1: true, Sprout: true, Ps4: true, Xbsx: true }, IsCoopLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true } in Dingo_1.0.32.5, { CustomInclusionCritera: null, IncludeOnPlatform: { Default: true, Ios: true, Ps5: true, Nx: true, Ps4: true, Xbsx: true, Linux: true, Xb1: true, Android: true, Osx: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in FC25, Madden25, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Default: true, Xbsx: true, Osx: true, Xb1: true, Ps5: true, Sprout: true, Nx: true, Ps4: true, Android: true, Linux: true }, IsCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true } in FC26, { CustomInclusionCritera: null, IncludeOnPlatform: { Xb1: true, Ios: true, Ps5: true, Default: true, Xbsx: true, Linux: true, Sprout: true, Android: true, Nx: true, Ps4: true, Osx: true }, IsSingleplayerLayer: true, IsNotCoopLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true } in Glacier, { CustomInclusionCritera: null, IncludeOnPlatform: { Ios: true, Nx: true, Default: true, Stadia: true, Android: true, Ps5: true, Xbsx: true, Osx: true, Ps4: true, Linux: true, Xb1: true }, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Morrison, { CustomInclusionCritera: null, IsNotCoopLayer: true, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true } in Talladega.<br/>
		/// </remarks>
		IRimeLayerInclusionSettings InclusionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalLayout: 'RimeAxisLayoutData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { SizingWeight: 1.0, SizingPivot: 0.0, OffsetStart: 0.0, AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5, { AnchorStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, OffsetEnd: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0 } in Glacier, { OffsetStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0 } in Morrison.<br/>
		/// </remarks>
		IRimeAxisLayoutData VerticalLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalLayout: 'RimeAxisLayoutData' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { SizingWeight: 1.0, SizingPivot: 0.0, OffsetStart: 0.0, AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { OffsetStart: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0, SizingPivot: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0 } in Dingo_1.0.32.5, { AnchorStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, OffsetEnd: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0 } in Glacier, { OffsetStart: 0.0, SizingWeight: 1.0, SizingPivot: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, AnchorStart: 0.0 } in Morrison.<br/>
		/// </remarks>
		IRimeAxisLayoutData HorizontalLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Padding: 'RimeEdgeSizes' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Default: { Left: 0, Top: 0, Right: 0, Bottom: 0 } in Beyond, Excalibur, FC25, FC26, Kingston, Madden25, Talladega, { Right: 0, top: 0, bottom: 0, Left: 0 } in Dingo, { Right: 0, Bottom: 0, Top: 0, Left: 0 } in Dingo_1.0.32.5, { Bottom: 0, Left: 0, Top: 0, Right: 0 } in Glacier, { Right: 0, Left: 0, Bottom: 0, Top: 0 } in Morrison.<br/>
		/// </remarks>
		IRimeEdgeSizes Padding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreationTime: 'RimeWidgetCreationTime' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison.<br/>
		/// </remarks>
		RimeWidgetCreationTime CreationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alpha: 'Float32' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 1.0 in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 256.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowDirection: 'RimeFlowDirection' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		RimeFlowDirection FlowDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 256.0 in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FitHeightToContent: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool FitHeightToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FitWidthToContent: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool FitWidthToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetWidth: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseWidgetWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetHeight: 'Boolean' in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool UseWidgetHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Morrison, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: true in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Morrison, Talladega.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa1d844fa: 'RimeAxisLayoutData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0xa1d844fa
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x45002e08: 'RimeAxisLayoutData' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { _field_0xc2e489a0: 0.0, _field_0xc9922b3e: 0.0, _field_0xf2782ec9: 0.0, _field_0x007b1b63: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Dingo.<br/>
		/// </remarks>
		IRimeAxisLayoutData _field_0x45002e08
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb931a04c: 'RimeAxisSizeConstraint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } } in Dingo.<br/>
		/// </remarks>
		IRimeAxisSizeConstraint _field_0xb931a04c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x80f935a8: 'RimeAxisSizeConstraint' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } } in Dingo.<br/>
		/// </remarks>
		IRimeAxisSizeConstraint _field_0x80f935a8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// a: 'Float32' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: 1.0 in Dingo.<br/>
		/// </remarks>
		float a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x15880afb: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x15880afb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb5aef919: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xb5aef919
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xec5afc1b: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0xec5afc1b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3592710d: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x3592710d
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7765e76a: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: false in Dingo.<br/>
		/// </remarks>
		bool _field_0x7765e76a
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xe28785a3: 'Boolean' in Dingo.<br/>
		/// Flags: Blittable in Dingo.<br/>
		/// Default: true in Dingo.<br/>
		/// </remarks>
		bool _field_0xe28785a3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WidthConstraint: 'RimeAxisSizeConstraint' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } } in Dingo_1.0.32.5, FC25, FC26, Madden25, { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } } in Glacier, Morrison.<br/>
		/// </remarks>
		IRimeAxisSizeConstraint WidthConstraint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightConstraint: 'RimeAxisSizeConstraint' in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26, Morrison.<br/>
		/// Default: { Minimum: { Value: 0.0, UseConstraint: false }, Maximum: { Value: 256.0, UseConstraint: false } } in Dingo_1.0.32.5, FC25, FC26, Madden25, { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } } in Glacier, Morrison.<br/>
		/// </remarks>
		IRimeAxisSizeConstraint HeightConstraint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetFitHeightToContent: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool UseWidgetFitHeightToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetFitWidthToContent: 'Boolean' in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: false in Dingo_1.0.32.5, FC26, Glacier.<br/>
		/// </remarks>
		bool UseWidgetFitWidthToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceName: 'CString' in Excalibur.<br/>
		/// Flags: LayoutImmutable in Excalibur.<br/>
		/// Default: "" in Excalibur.<br/>
		/// </remarks>
		string InstanceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceNameHash: 'UInt32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		uint InstanceNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
