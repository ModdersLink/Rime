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
	/// DelMarFieldOfViewCameraControllerData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDelMarFieldOfViewCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// FOV: 'DynamicCameraFloat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: 55.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraFloat FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FovMultiplier: 'DynamicCameraFloat' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Variable: null, Value: 1.0 } in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IDynamicCameraFloat FovMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputComponent: 'OneDimensionalInputCameraControllerData' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IOneDimensionalInputCameraControllerData? InputComponent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
