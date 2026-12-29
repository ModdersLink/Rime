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
	/// DylanSphereLinearCompressorCollisionCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IDylanSphereLinearCompressorCollisionCameraControllerData :
		ISphereLinearCompressorCollisionCameraControllerData
	{
		/// <remarks>
		/// WaterInteractCollisionRadius: 'DynamicCameraFloat' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: 0.5 } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraFloat WaterInteractCollisionRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollideWithWater: 'DynamicCameraBoolean' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Variable: null, Value: false } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraBoolean CollideWithWater
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
