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
	/// RimeWidgetReferenceElementData, declared in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Casablanca, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IRimeWidgetReferenceElementData :
		IRimeWidgetReferenceBaseData,
		IUIElementWidgetReferenceEntityData,
		ILogicReferenceObjectData
	{
		/// <remarks>
		/// HorizontalLayout: 'RimeAxisLayoutData' in Casablanca, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: { AnchorStart: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0, OffsetEnd: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Casablanca, { AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, OffsetStart: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in PVZGW3, { OffsetEnd: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0, OffsetStart: 0.0, SizingPivot: 0.0, AnchorStart: 0.0 } in Roboto.<br/>
		/// </remarks>
		new IRimeAxisLayoutData HorizontalLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalLayout: 'RimeAxisLayoutData' in Casablanca, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: { AnchorStart: 0.0, AnchorEnd: 0.0, OffsetStart: 0.0, OffsetEnd: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in Casablanca, { AnchorStart: 0.0, AnchorEnd: 0.0, OffsetEnd: 0.0, OffsetStart: 0.0, SizingPivot: 0.0, SizingWeight: 1.0 } in PVZGW3, { OffsetEnd: 0.0, AnchorEnd: 0.0, SizingWeight: 1.0, OffsetStart: 0.0, SizingPivot: 0.0, AnchorStart: 0.0 } in Roboto.<br/>
		/// </remarks>
		new IRimeAxisLayoutData VerticalLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FitWidthToContent: 'Boolean' in Casablanca, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: false in Casablanca, PVZGW3, Roboto.<br/>
		/// </remarks>
		new bool FitWidthToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FitHeightToContent: 'Boolean' in Casablanca, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, PVZGW3, Roboto.<br/>
		/// Default: false in Casablanca, PVZGW3, Roboto.<br/>
		/// </remarks>
		new bool FitHeightToContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorValue: 'ColorListValue' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// Default: { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, Asset: null, AccessibleAsset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in PVZGW3, { RawColor: { x: 1.0, y: 1.0, z: 1.0 }, AccessibleAsset: null, Asset: null, SelectedColorId: "00000000-0000-0000-0000-000000000000" } in Roboto.<br/>
		/// </remarks>
		new IColorListValue ColorValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Color: 'Vec3' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		new IVec3 Color
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformPivot: 'Vec3' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.5, y: 0.5, z: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		new IVec3 TransformPivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InclusionSettings: 'RimeLayerInclusionSettings' in PVZGW3, Roboto.<br/>
		/// Flags: none in PVZGW3, Roboto.<br/>
		/// Default: { CustomInclusionCritera: null, IsSingleplayerLayer: true, IsMultiplayerLayer: true, IsCoopLayer: true, IsNotCoopLayer: true } in PVZGW3, { CustomInclusionCritera: null, IsCoopLayer: true, IsMultiplayerLayer: true, IsNotCoopLayer: true, IsSingleplayerLayer: true } in Roboto.<br/>
		/// </remarks>
		new IRimeLayerInclusionSettings InclusionSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternativeLayout: 'RimeOptionalLayoutData' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IRimeOptionalLayoutData? AlternativeLayout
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
		/// Alpha: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 1.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		new float Alpha
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FlowDirection: 'RimeFlowDirection' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		new RimeFlowDirection FlowDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Height: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 256.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		new float Height
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Width: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 256.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		new float Width
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: true in PVZGW3, Roboto.<br/>
		/// </remarks>
		new bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetWidth: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: true in PVZGW3, Roboto.<br/>
		/// </remarks>
		new bool UseWidgetWidth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseWidgetHeight: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: true in PVZGW3, Roboto.<br/>
		/// </remarks>
		new bool UseWidgetHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RtlAlternativeLayout: 'RimeOptionalLayoutData' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IRimeOptionalLayoutData? RtlAlternativeLayout
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceName: 'CString' in Roboto.<br/>
		/// Flags: LayoutImmutable in Roboto.<br/>
		/// Default: "" in Roboto.<br/>
		/// </remarks>
		new string InstanceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InstanceNameHash: 'UInt32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		new uint InstanceNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CreateWidgetOnEvent: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool CreateWidgetOnEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
