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
	/// MoveWaypointData, declared in Beyond, Contact, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IMoveWaypointData :
		IWaypointData,
		IAbstractPVZWaypointData
	{
		/// <remarks>
		/// Radius: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 1.0 in Beyond, Contact.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightTolerance: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 2.5 in Beyond, Contact.<br/>
		/// </remarks>
		float HeightTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WorldAngle: 'Float32' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: 0.0 in Beyond, Contact.<br/>
		/// </remarks>
		float WorldAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideAngle: 'Boolean' in Beyond, Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact.<br/>
		/// Default: false in Beyond, Contact.<br/>
		/// </remarks>
		bool OverrideAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveTask: 'MoveTaskData' in PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW2, PVZGW3.<br/>
		/// Default: { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, WaitTime: 0.0, MoverTune: null, AlmostFinishedDistance: 3.0, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false } in PVZGW2, { WantedPos: { x: -44444.0, y: -44444.0, z: -44444.0 }, MoverTune: null, WaitTime: 0.0, AlmostFinishedDistance: 3.0, OnlySignalAlmostFinishedWhenMovingTowardsWaypoint: false } in PVZGW3.<br/>
		/// </remarks>
		IMoveTaskData MoveTask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
