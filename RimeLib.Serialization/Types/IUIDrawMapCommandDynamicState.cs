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
	/// UIDrawMapCommandDynamicState, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IUIDrawMapCommandDynamicState
	{
		/// <remarks>
		/// MapDrawInfo: 'UIMapDrawInfo' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Rotation: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Color: { x: 1.0, y: 1.0, z: 1.0, w: 1.0 }, Rect: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, RotationPivot: { x: 0.0, y: 0.0 }, PixelsPerMeter: 0.0, FieldFlagTeleported0: 0 } in Roboto.<br/>
		/// </remarks>
		IUIMapDrawInfo MapDrawInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShaderParameters: 'Vec4' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVec4 ShaderParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapUpdateInfo: 'UIMapUpdateInfo' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Size: { x: 0.0, y: 0.0 }, CenterWorldSpace: { x: 0.0, y: 0.0 }, FieldFlagTeleported0: 0 } in Roboto.<br/>
		/// </remarks>
		IUIMapUpdateInfo MapUpdateInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
