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
	/// TargetCameraControllerData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ITargetCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// DistanceOffset: 'DynamicCameraFloat' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Variable: null, Value: 0.0 } in Glacier.<br/>
		/// </remarks>
		IDynamicCameraFloat DistanceOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
