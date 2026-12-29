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
	/// BFUI3DMinimapDynamicState, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IBFUI3DMinimapDynamicState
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
		/// CustomViewTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform CustomViewTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicCombatArea: 'DynamicCombatAreaData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { _field_0x3f9ea8b3: { X: 0.0, Y: 0.0, Z: 0.0, w: 0.0 }, _field_0xac3177ec: null } in Glacier.<br/>
		/// </remarks>
		IDynamicCombatAreaData DynamicCombatArea
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PanningReferenceWorldPosition: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 PanningReferenceWorldPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomViewPos: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 CustomViewPos
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x64f4ca03: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 _field_0x64f4ca03
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5db57983: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 _field_0x5db57983
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConceptPlayerFire: 'MinimapSdfData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Shapes: null, _field_0x63dcbc87: 0 } in Glacier.<br/>
		/// </remarks>
		IMinimapSdfData ConceptPlayerFire
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverlayShapeData: 'MinimapOverlayShapeData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { ShapeAlpha: null, ShapeColorIndex: null } in Glacier.<br/>
		/// </remarks>
		IMinimapOverlayShapeData OverlayShapeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicInstances: 'DynamicInstanceData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDynamicInstanceData> DynamicInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ObjectivesAux: 'MinimapObjectivesDataAux[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMinimapObjectivesDataAux> ObjectivesAux
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicCircleS: 'DynamicCircleData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDynamicCircleData> DynamicCircleS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Objectives: 'MinimapObjectivesData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMinimapObjectivesData> Objectives
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CursorPosition: 'Vec2' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec2 CursorPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomStepSize: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float ZoomStepSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Opacity: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Opacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf54502e8: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float _field_0xf54502e8
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PadPanningSensitivity: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float PadPanningSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomSensitivity: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float ZoomSensitivity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GamepadPanningStick: 'MinimapPanningStick' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		MinimapPanningStick GamepadPanningStick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomViewMode: 'CustomViewMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		CustomViewMode CustomViewMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateBitFlags: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint StateBitFlags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CustomViewAnimTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float CustomViewAnimTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseOpacity: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool UseOpacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPanning: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool IsPanning
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableMeshRendering: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool DisableMeshRendering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerTransformSpace: 'TransformSpaceHandle' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformSpaceHandle PlayerTransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransformSpace: 'TransformSpaceHandle' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITransformSpaceHandle CameraTransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
