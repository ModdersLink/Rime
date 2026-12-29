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
	/// RimeScreenDynamicState, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto.<br/>
	/// </remarks>
	public interface IRimeScreenDynamicState
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in PVZGW3, Roboto.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreferredRect: 'Vec4' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec4 PreferredRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayRect: 'Vec4' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec4 DisplayRect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorFilterLinear: 'Vec4' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec4 ColorFilterLinear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutPosition: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 LayoutPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewportSize: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 ViewportSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VirtualScreenSize: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 VirtualScreenSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaledViewportSize: 'Vec2' in PVZGW3.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3.<br/>
		/// </remarks>
		IVec2 ScaledViewportSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RootWidgetSize: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 RootWidgetSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutSize: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 LayoutSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NormalizedMousePosition: 'Vec2' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0 } in PVZGW3, Roboto.<br/>
		/// </remarks>
		IVec2 NormalizedMousePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Scale: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 1.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		float Scale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTargetTriggerCount: 'UInt32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		uint RenderTargetTriggerCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalFadeValue: 'Float32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 1.0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		float GlobalFadeValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt32' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		uint FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClearRenderTarget: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool ClearRenderTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Visible: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: true in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool Visible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTargetOnTrigger: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool RenderTargetOnTrigger
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableDepthCulling: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool EnableDepthCulling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: false in PVZGW3, Roboto.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagTeleported0: 'UInt8' in PVZGW3, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW3, Roboto.<br/>
		/// Default: 0 in PVZGW3, Roboto.<br/>
		/// </remarks>
		byte FieldFlagTeleported0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
