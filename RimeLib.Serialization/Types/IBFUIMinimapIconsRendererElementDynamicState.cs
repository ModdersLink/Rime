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
	/// BFUIMinimapIconsRendererElementDynamicState, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIMinimapIconsRendererElementDynamicState
	{
		/// <remarks>
		/// BaseLayoutData: 'RimeBaseLayoutData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, HeightConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, WidthConstraint: { Maximum: { Value: 256.0, UseConstraint: false }, Minimum: { Value: 0.0, UseConstraint: false } }, Padding: { Bottom: 0, Left: 0, Top: 0, Right: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, AnchorBottom: 0.0, OffsetBottom: 0.0, AuthoredHeight: 0.0, BlendMode: 0, OffsetRight: 0.0, AnchorTop: 0.0, AnchorLeft: 0.0, FieldFlagTeleported0: 0, AuthoredWidth: 0.0, OffsetLeft: 0.0, AnchorRight: 0.0, OffsetTop: 0.0, Visible: true, FitWidthToContent: false, FitHeightToContent: false } in Glacier.<br/>
		/// </remarks>
		IRimeBaseLayoutData BaseLayoutData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldTransform: 'Mat4' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { m11: 1.0, m12: 0.0, m13: 0.0, m14: 0.0, m21: 0.0, m22: 1.0, m23: 0.0, m24: 0.0, m31: 0.0, m32: 0.0, m33: 1.0, m34: 0.0, m41: 0.0, m42: 0.0, m43: 0.0, m44: 1.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IMat4 WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconData: 'DiceUIWorldIconHandle[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceUIWorldIconHandle> IconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelSize: 'Vec2' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec2 LevelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimapViewRadius: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float MinimapViewRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Use3dMinimapSystemProjection: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool Use3dMinimapSystemProjection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseLevelSize: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool UseLevelSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Base: 'DiceUIWorldIconRendererElementBaseDynamicState' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { BaseLayoutData: { Transform: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, ColorLinear: { X: 1.0, Y: 1.0, Z: 1.0, w: 1.0 }, TransformPivot: { X: 0.5, Y: 0.5, Z: 0.0 }, Padding: { Left: 0, Top: 0, Right: 0, Bottom: 0 }, SizingWeight: { X: 1.0, Y: 1.0 }, SizingPivot: { X: 0.0, Y: 0.0 }, BlendMode: 0, AnchorBottom: 0.0, OffsetTop: 0.0, AnchorLeft: 0.0, OffsetRight: 0.0, OffsetLeft: 0.0, AuthoredWidth: 0.0, AnchorRight: 0.0, AuthoredHeight: 0.0, AnchorTop: 0.0, OffsetBottom: 0.0, FieldFlagTeleported0: 0, Visible: true, FitHeightToContent: false, FitWidthToContent: false }, BulkRendererContext: null, IconData: null, BulkIconData: null } in Kingston.<br/>
		/// </remarks>
		IDiceUIWorldIconRendererElementBaseDynamicState Base
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x365ca3d1: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0x365ca3d1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformSpaceHandle: 'TransformSpaceHandle' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		ITransformSpaceHandle TransformSpaceHandle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
