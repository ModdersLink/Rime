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
	/// ScriptedObjectiveData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IScriptedObjectiveData :
		IObjectiveData
	{
		/// <summary>
		/// The type of ScriptedObjectiveData.MoveSpeed, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDesiredSpeed: 'DesiredSpeed' from Glacier.<br/>
		/// DesiredMoveSpeed: 'DesiredMoveSpeed' from Kingston.<br/>
		/// </remarks>
		public union MoveSpeedUnion(IDesiredSpeed, DesiredMoveSpeed);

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
		/// MoveSpeed: 'DesiredSpeed' in Glacier, 'DesiredMoveSpeed' in Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: { _field_0x4f34238a: 1.0, SoldierDesiredMoveSpeed: 4 } in Glacier, 1 in Kingston.<br/>
		/// </remarks>
		MoveSpeedUnion MoveSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Range: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float Range
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stance: 'AIStanceType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1 in Glacier, Kingston.<br/>
		/// </remarks>
		AIStanceType Stance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x44225074: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x44225074
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CompleteOnInsideRange: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool CompleteOnInsideRange
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
