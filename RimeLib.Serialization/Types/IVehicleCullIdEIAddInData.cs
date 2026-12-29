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
	/// VehicleCullIdEIAddInData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVehicleCullIdEIAddInData :
		IEIAddInData
	{
		/// <remarks>
		/// CullIdOverride: 'CameraCullId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICameraCullId? CullIdOverride
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CullIdMode: 'CullIdOverrideEIAddInMode' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		CullIdOverrideEIAddInMode CullIdMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
