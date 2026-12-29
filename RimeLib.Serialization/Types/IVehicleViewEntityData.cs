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
	/// VehicleViewEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IVehicleViewEntityData :
		IEntityData
	{
		/// <remarks>
		/// VehicleViewEntryTypeScoringRules: 'VehicleViewEntryTypeScoringRules[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IVehicleViewEntryTypeScoringRules> VehicleViewEntryTypeScoringRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
