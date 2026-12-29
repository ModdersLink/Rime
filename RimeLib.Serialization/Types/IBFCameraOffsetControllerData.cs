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
	/// BFCameraOffsetControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFCameraOffsetControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// OffsetTransform: 'DynamicCameraLinearTransform' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, Variable: null } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraLinearTransform OffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetWeight: 'DynamicCameraFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraFloat OffsetWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ParentTransformWeight: 'DynamicCameraFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraFloat ParentTransformWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
