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
	/// CommonRaceVehicleConfigData, declared in Excalibur, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
	/// </remarks>
	public interface ICommonRaceVehicleConfigData :
		IGameDataContainer
	{
		/// <remarks>
		/// Input: 'VehicleInputData' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Genesis, Jupiter, none in NFS12, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { RollInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, BrakeDeadzone: 0.0, YawDeadzone: 0.0, RollInertiaOutDuration: 0.0, YawInertiaInDuration: 0.0, ThrottleDeadzone: 0.0, RollInertiaMinRatio: 0.2, YawInertiaMinRatio: 0.2, BrakeInertiaMinRatio: 0.2, ThrottleInertiaOutDuration: 0.0, BrakeInertiaInDuration: 0.0, BrakeInertiaOutDuration: 0.0, PitchDeadzone: 0.0, ThrottleInertiaInDuration: 0.0, PitchInertiaInDuration: 0.0, PitchInertiaOutDuration: 0.0, RollDeadzone: 0.0, ThrottleInertiaMinRatio: 0.2, YawInertiaOutDuration: 0.0 } in Excalibur, { ThrottleDeadzone: 0.0, BrakeDeadzone: 0.0, YawDeadzone: 0.0, PitchDeadzone: 0.0, RollDeadzone: 0.0, ThrottleInertiaOutDuration: 0.0, ThrottleInertiaInDuration: 0.0, ThrottleInertiaMinRatio: 0.2, BrakeInertiaOutDuration: 0.0, BrakeInertiaInDuration: 0.0, BrakeInertiaMinRatio: 0.2, YawInertiaOutDuration: 0.0, YawInertiaInDuration: 0.0, YawInertiaMinRatio: 0.2, PitchInertiaOutDuration: 0.0, PitchInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, RollInertiaOutDuration: 0.0, RollInertiaInDuration: 0.0, RollInertiaMinRatio: 0.2 } in Genesis, Jupiter, NFS12, { RollInertiaOutDuration: 0.0, YawInertiaMinRatio: 0.2, ThrottleDeadzone: 0.0, PitchDeadzone: 0.0, PitchInertiaInDuration: 0.0, BrakeInertiaOutDuration: 0.0, ThrottleInertiaInDuration: 0.0, RollInertiaInDuration: 0.0, RollInertiaMinRatio: 0.2, ThrottleInertiaMinRatio: 0.2, YawInertiaInDuration: 0.0, YawInertiaOutDuration: 0.0, ThrottleInertiaOutDuration: 0.0, BrakeInertiaMinRatio: 0.2, RollDeadzone: 0.0, PitchInertiaOutDuration: 0.0, YawDeadzone: 0.0, BrakeInertiaInDuration: 0.0, PitchInertiaMinRatio: 0.2, BrakeDeadzone: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVehicleInputData Input
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeStoppingTime: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeStoppingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFrictionBreakVelocityMod: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float StaticFrictionBreakVelocityMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeEnteringTime: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeEnteringTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StaticFrictionBreakCollisionMod: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 1.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float StaticFrictionBreakCollisionMod
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeAtReset: 'VehicleMode' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto, none in NFS12.<br/>
		/// Default: 0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		VehicleMode VehicleModeAtReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeStartingTime: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 3.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeStartingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VehicleModeChangeLeavingTime: 'Float32' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 3.0 in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float VehicleModeChangeLeavingTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseStandStillBrake: 'Boolean' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		bool UseStandStillBrake
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseStandStillSleep: 'Boolean' in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: true in Excalibur, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		bool UseStandStillSleep
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhysicsCurves: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection PhysicsCurves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarCommonSteering: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection CarCommonSteering
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CarCommon: 'AttribSysCollection' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ClassKey: 0, CollectionKey: 0 } in NFS12.<br/>
		/// </remarks>
		IAttribSysCollection CarCommon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
