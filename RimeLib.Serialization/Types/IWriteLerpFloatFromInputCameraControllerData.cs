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
	/// WriteLerpFloatFromInputCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IWriteLerpFloatFromInputCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// TransitionTime: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat TransitionTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowInterruptLerpOnInputChange: 'DynamicCameraBoolean' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: true } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraBoolean AllowInterruptLerpOnInputChange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputFloat: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 0.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat InputFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EasingCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? EasingCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputFloat: 'CameraFloatAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICameraFloatAsset? OutputFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunicationMode: 'CameraControllerCommunicationMode' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		CameraControllerCommunicationMode CommunicationMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CommunicationKeyHash: 'UInt32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		uint CommunicationKeyHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
