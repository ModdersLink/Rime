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
	/// CreditsElementDataDynamicState, declared in Excalibur, PVZGW3, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface ICreditsElementDataDynamicState
	{
		/// <summary>
		/// The type of CreditsElementDataDynamicState.BaseLayoutData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeBaseLayoutData: 'RimeBaseLayoutData' from Excalibur.<br/>
		/// IRimeElementBaseLayoutData: 'RimeElementBaseLayoutData' from PVZGW3, Roboto.<br/>
		/// </remarks>
		public union BaseLayoutDataUnion(IRimeBaseLayoutData, IRimeElementBaseLayoutData);

		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Excalibur, 'RimeElementBaseLayoutData' in PVZGW3, Roboto.<br/>
		/// Flags: none in Excalibur, Blittable | Homogeneous in PVZGW3, Roboto.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AuthoredWidth: 0.0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorBottom: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, OffsetTop: 0.0, FieldFlagTeleported0: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, AlphaHandle: null, TransformHandle: null, LayoutInfoHandle: null } in Excalibur, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AlternativeSizingWeight: { x: 1.0, y: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AlternativeSizingPivot: { x: 0.0, y: 0.0 }, OffsetRight: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, AlternativeAnchorLeft: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetTop: 0.0, AlternativeOffsetLeft: 0.0, AnchorBottom: 0.0, AlternativeOffsetRight: 0.0, AnchorTop: 0.0, AlternativeAnchorBottom: 0.0, OffsetLeft: 0.0, AlternativeOffsetTop: 0.0, AuthoredWidth: 0.0, AlternativeAnchorTop: 0.0, AlternativeAnchorRight: 0.0, AlternativeOffsetBottom: 0.0, FieldFlagTeleported0: 0, LayoutInfoHandleId: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, HasAlternativeLayoutData: false } in PVZGW3, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, OffsetTop: 0.0, AnchorBottom: 0.0, AnchorLeft: 0.0, BlendMode: 0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, OffsetRight: 0.0, AuthoredWidth: 0.0, OffsetLeft: 0.0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, HasRtlAlternativeLayoutData: false, FitHeightToContent: false, Visible: true, FitWidthToContent: false } in Roboto.<br/>
		/// </remarks>
		BaseLayoutDataUnion BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollAnimationStyle: 'CreditsAnimationStyle' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		ICreditsAnimationStyle? ScrollAnimationStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryDataHandles: 'RimeDataHandle[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IRimeDataHandle> EntryDataHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'CreditsElementState' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		CreditsElementState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollSpeedScale: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1.0 in Excalibur.<br/>
		/// </remarks>
		float ScrollSpeedScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Excalibur, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW3, Roboto.<br/>
		/// Default: 0 in Excalibur, PVZGW3, Roboto.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagTeleported0: 'UInt8' in Excalibur, PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, PVZGW3, Roboto.<br/>
		/// Default: 0 in Excalibur, PVZGW3, Roboto.<br/>
		/// </remarks>
		byte FieldFlagTeleported0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Children: 'RimeDataHandle[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IRimeDataHandle> Children
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ItemSpacing: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float ItemSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartIndex: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint StartIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollSpeed: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0.0 in PVZGW3, 1.0 in Roboto.<br/>
		/// </remarks>
		float ScrollSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntryLayoutInfo: 'CreditsEntryLayoutInfo[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<ICreditsEntryLayoutInfo> EntryLayoutInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FirstEntryY: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.0 in Roboto.<br/>
		/// </remarks>
		float FirstEntryY
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
