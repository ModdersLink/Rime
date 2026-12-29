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
	/// BFFreePositionCameraControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFFreePositionCameraControllerData :
		IOneDimensionalInputCameraControllerData
	{
		/// <remarks>
		/// InitialTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform InitialTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveSpeedMultiplier: 'DynamicCameraFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraFloat MoveSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RotateSpeedMultiplier: 'DynamicCameraFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraFloat RotateSpeedMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputElevate: 'OneDimensionalInputCameraControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IOneDimensionalInputCameraControllerData? InputElevate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputYawPitch: 'TwoDimensionalInputCameraControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITwoDimensionalInputCameraControllerData? InputYawPitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputTranslate: 'TwoDimensionalInputCameraControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ITwoDimensionalInputCameraControllerData? InputTranslate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
