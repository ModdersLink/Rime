///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>SoldierTestEntityData, in Venice, Warsaw.</summary>
public interface ISoldierTestEntityData : ISpatialEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	float ActiveInputRecording { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AuthoritativeAimingActive { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AuthoritativePitch { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float AuthoritativeYaw { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string CameraMovementsFilename { get; set; }
	/// <summary>In Venice.</summary>
	RefArray<IGameObjectData> Components { get; set; }
	/// <summary>In Venice.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FireCounterMeasure { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FireInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IInputRecorderData> InputRecorder { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float JumpInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float PitchInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ProneInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RandomSeed { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RollInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RunAutomatically { get; set; }
	/// <summary>In Venice.</summary>
	sbyte RuntimeComponentCount { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float SpecialAnimationIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool SprintInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IMovementActionData> StartSequence { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IMovementActionRoot> StartSequenceRoot { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StrafeInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	TeamId Team { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IAsset> Template { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoldierBlueprint> TestSoldier { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IVehicleBlueprint> TestVehicle { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ThrottleInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IRawFileAsset> UnlocksProfile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool UseUnlocksProfile { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float YawInputVal { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float ZoomInputVal { get; set; }
}
