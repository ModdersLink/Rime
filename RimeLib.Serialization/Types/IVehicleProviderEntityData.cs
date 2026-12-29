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
	/// VehicleProviderEntityData, declared in Genesis, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, NFS12, Roboto.<br/>
	/// </remarks>
	public interface IVehicleProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// Vehicles: 'AttribSysCollection[]' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IList<IAttribSysCollection> Vehicles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
