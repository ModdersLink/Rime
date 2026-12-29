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
	/// ConstrainRotationToAnimatableBoneCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IConstrainRotationToAnimatableBoneCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// PitchLimit: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 45.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat PitchLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawLimit: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 45.0 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat YawLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOffCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? BlendOffCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOnCurve: 'FloatCurve' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IFloatCurve? BlendOnCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableBoneName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "AITrajectory" in Morrison.<br/>
		/// </remarks>
		string AnimatableBoneName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOffTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.25 in Morrison.<br/>
		/// </remarks>
		float BlendOffTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendOnTime: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.5 in Morrison.<br/>
		/// </remarks>
		float BlendOnTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
