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
	/// WriteFloatFromInputCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IWriteFloatFromInputCameraControllerData :
		ICameraControllerData
	{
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
		/// OutputFloat: 'CameraFloatAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICameraFloatAsset? OutputFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
