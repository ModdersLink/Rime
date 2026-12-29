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
	/// VehicleAttachedZiplineComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVehicleAttachedZiplineComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Ziplines: 'VehicleAttachedZipline[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVehicleAttachedZipline?> Ziplines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
