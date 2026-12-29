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
	/// AimEntityCameraControllerData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IAimEntityCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// Offset: 'DynamicCameraLinearTransform' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, Variable: null } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraLinearTransform Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimEntityLinkName: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// Default: "AimEntity" in Glacier, Kingston.<br/>
		/// </remarks>
		string AimEntityLinkName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraOffsetPinName: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "CameraOffset" in Glacier.<br/>
		/// </remarks>
		string CameraOffsetPinName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableRenderUpdates: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool EnableRenderUpdates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5cf3cb47: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "YawPivotTransform" in Kingston.<br/>
		/// </remarks>
		string _field_0x5cf3cb47
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x3561b745: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "PitchPivotTransform" in Kingston.<br/>
		/// </remarks>
		string _field_0x3561b745
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransformPropertyName: 'CString' in Kingston.<br/>
		/// Flags: LayoutImmutable in Kingston.<br/>
		/// Default: "CameraTransform" in Kingston.<br/>
		/// </remarks>
		string CameraTransformPropertyName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
