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
	/// WriteVec3FromInputCameraControllerData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IWriteVec3FromInputCameraControllerData :
		ICameraControllerData
	{
		/// <remarks>
		/// InputVec3: 'DynamicCameraVec3' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { Value: { x: 0.0, y: 0.0, z: 0.0 }, Variable: null } in Morrison.<br/>
		/// </remarks>
		IDynamicCameraVec3 InputVec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputVec3: 'CameraVec3Asset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ICameraVec3Asset? OutputVec3
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
