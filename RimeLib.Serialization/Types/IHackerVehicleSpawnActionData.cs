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
	/// HackerVehicleSpawnActionData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// Default of CommanderActionBaseData.ActionType: 6 in Havana.<br/>
	/// Default of CommanderActionBaseData.InstanceExecutionDuration: -1.0 in Havana.<br/>
	/// </remarks>
	public interface IHackerVehicleSpawnActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// VehiclePrefabBlueprint: 'PrefabBlueprint' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IPrefabBlueprint? VehiclePrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
