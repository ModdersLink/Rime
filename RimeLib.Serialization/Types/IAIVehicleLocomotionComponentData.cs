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
	/// AIVehicleLocomotionComponentData, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAIVehicleLocomotionComponentData :
		IComponentData
	{
		/// <remarks>
		/// AILocomotion: 'VehicleLocomotionData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IVehicleLocomotionData? AILocomotion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIPid: 'VehiclePidData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IVehiclePidData? AIPid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
