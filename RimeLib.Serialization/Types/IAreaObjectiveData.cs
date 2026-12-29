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
	/// AreaObjectiveData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAreaObjectiveData :
		IObjectiveData
	{
		/// <remarks>
		/// BehaviorData: 'ObjectiveBehaviorData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IObjectiveBehaviorData? BehaviorData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleData: 'ObjectiveVehicleData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IObjectiveVehicleData? VehicleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TacticType: 'TacticalObjectiveType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		TacticalObjectiveType TacticType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
