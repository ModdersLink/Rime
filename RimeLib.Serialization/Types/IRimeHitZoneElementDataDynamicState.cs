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
	/// RimeHitZoneElementDataDynamicState, declared in PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in PVZGW3, Roboto, Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface IRimeHitZoneElementDataDynamicState
	{
		/// <summary>
		/// The type of RimeHitZoneElementDataDynamicState.BaseLayoutData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IRimeElementBaseLayoutData: 'RimeElementBaseLayoutData' from PVZGW3, Roboto.<br/>
		/// IRimeBaseLayoutData: 'RimeBaseLayoutData' from Talladega.<br/>
		/// </remarks>
		public union BaseLayoutDataUnion(IRimeElementBaseLayoutData, IRimeBaseLayoutData);

		/// <remarks>
		/// BaseLayoutData: 'RimeElementBaseLayoutData' in PVZGW3, Roboto, 'RimeBaseLayoutData' in Talladega.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3, Roboto, Blittable in Talladega.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AlternativeSizingWeight: { x: 1.0, y: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AlternativeSizingPivot: { x: 0.0, y: 0.0 }, OffsetRight: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, AlternativeAnchorLeft: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetTop: 0.0, AlternativeOffsetLeft: 0.0, AnchorBottom: 0.0, AlternativeOffsetRight: 0.0, AnchorTop: 0.0, AlternativeAnchorBottom: 0.0, OffsetLeft: 0.0, AlternativeOffsetTop: 0.0, AuthoredWidth: 0.0, AlternativeAnchorTop: 0.0, AlternativeAnchorRight: 0.0, AlternativeOffsetBottom: 0.0, FieldFlagTeleported0: 0, LayoutInfoHandleId: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, HasAlternativeLayoutData: false } in PVZGW3, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, OffsetTop: 0.0, AnchorBottom: 0.0, AnchorLeft: 0.0, BlendMode: 0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, OffsetRight: 0.0, AuthoredWidth: 0.0, OffsetLeft: 0.0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, HasRtlAlternativeLayoutData: false, FitHeightToContent: false, Visible: true, FitWidthToContent: false } in Roboto, { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { x: 1.0, y: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AuthoredWidth: 0.0, AnchorTop: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetLeft: 0.0, OffsetRight: 0.0, AnchorBottom: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, OffsetTop: 0.0, AlphaHandleId: 0, TransformHandleId: 0, LayoutInfoHandleId: 0, FieldFlagTeleported0: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true } in Talladega.<br/>
		/// </remarks>
		BaseLayoutDataUnion BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in PVZGW3, Roboto, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto, Talladega.<br/>
		/// Default: 0 in PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
