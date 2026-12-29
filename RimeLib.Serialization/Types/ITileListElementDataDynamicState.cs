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
	/// TileListElementDataDynamicState, declared in PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in PVZGW3.<br/>
	/// </remarks>
	public interface ITileListElementDataDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeElementBaseLayoutData' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { Transform: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } }, TransformPivot: { x: 0.5, y: 0.5, z: 0.0 }, ColorLinear: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, SizingPivot: { x: 0.0, y: 0.0 }, AlternativeSizingWeight: { x: 1.0, y: 1.0 }, SizingWeight: { x: 1.0, y: 1.0 }, AlternativeSizingPivot: { x: 0.0, y: 0.0 }, OffsetRight: 0.0, BlendMode: 0, AuthoredHeight: 0.0, AnchorLeft: 0.0, AlternativeAnchorLeft: 0.0, AnchorRight: 0.0, OffsetBottom: 0.0, OffsetTop: 0.0, AlternativeOffsetLeft: 0.0, AnchorBottom: 0.0, AlternativeOffsetRight: 0.0, AnchorTop: 0.0, AlternativeAnchorBottom: 0.0, OffsetLeft: 0.0, AlternativeOffsetTop: 0.0, AuthoredWidth: 0.0, AlternativeAnchorTop: 0.0, AlternativeAnchorRight: 0.0, AlternativeOffsetBottom: 0.0, FieldFlagTeleported0: 0, LayoutInfoHandleId: 0, FitWidthToContent: false, FitHeightToContent: false, Visible: true, HasAlternativeLayoutData: false } in PVZGW3.<br/>
		/// </remarks>
		IRimeElementBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileLayoutPositionOffsets: 'Vec3[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IVec3> TileLayoutPositionOffsets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RimeHandles: 'RimeDataHandle[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IRimeDataHandle> RimeHandles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HiddenStates: 'Boolean[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<bool> HiddenStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSizes: 'Vec2[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IList<IVec2> TileSizes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollingSettings: 'RimeListElementScrollingSettings' in PVZGW3.<br/>
		/// Flags: none in PVZGW3.<br/>
		/// </remarks>
		IRimeListElementScrollingSettings? ScrollingSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScrollPosition: 'Vec2' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec2 ScrollPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveIndex: 'UInt32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		uint ActiveIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHeight: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float MaxHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TileSpacing: 'Float32' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0.0 in PVZGW3.<br/>
		/// </remarks>
		float TileSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt16' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		ushort FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeleportScroll: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool TeleportScroll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagTeleported0: 'UInt8' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: 0 in PVZGW3.<br/>
		/// </remarks>
		byte FieldFlagTeleported0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClipContent: 'Boolean' in PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3.<br/>
		/// Default: false in PVZGW3.<br/>
		/// </remarks>
		bool ClipContent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
