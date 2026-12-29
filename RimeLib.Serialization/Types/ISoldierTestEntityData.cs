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
	/// SoldierTestEntityData, declared in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISoldierTestEntityData :
		ISpatialEntityData,
		IGameComponentEntityData,
		IGameEntityData
	{
		/// <summary>
		/// The type of SoldierTestEntityData.TestSoldier, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISoldierBlueprint?: 'SoldierBlueprint' from Casablanca, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// ICharacterBlueprint?: 'CharacterBlueprint' from DAI.<br/>
		/// </remarks>
		public union TestSoldierUnion(ISoldierBlueprint?, ICharacterBlueprint?);

		/// <summary>
		/// The type of SoldierTestEntityData.Template, which differs between games.
		/// </summary>
		/// <remarks>
		/// ICharacterSpawnTemplateData?: 'CharacterSpawnTemplateData' from Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// ISoldierSpawnTemplateData?: 'SoldierSpawnTemplateData' from NFS12, Venice.<br/>
		/// </remarks>
		public union TemplateUnion(ICharacterSpawnTemplateData?, ISoldierSpawnTemplateData?);

		/// <remarks>
		/// TestSoldier: 'SoldierBlueprint' in Casablanca, Havana, NFS12, Tunguska, Venice, Warsaw, 'CharacterBlueprint' in DAI.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TestSoldierUnion TestSoldier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Template: 'CharacterSpawnTemplateData' in Casablanca, Havana, Tunguska, Warsaw, 'SoldierSpawnTemplateData' in NFS12, Venice.<br/>
		/// Flags: none in Casablanca, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TemplateUnion Template
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TestVehicle: 'VehicleBlueprint' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IVehicleBlueprint? TestVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlocksProfile: 'RawFileAsset' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IRawFileAsset? UnlocksProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Team: 'TeamId' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, Tunguska, Warsaw, none in NFS12, Venice.<br/>
		/// Default: 1 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomSeed: 'Int32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1023493 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		int RandomSeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartSequence: 'MovementActionData' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IMovementActionData? StartSequence
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartSequenceRoot: 'MovementActionRoot' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IMovementActionRoot? StartSequenceRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraMovementsFilename: 'CString' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: "SoldierTestCamera" in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		string CameraMovementsFilename
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InputRecorder: 'InputRecorderData' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: none in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		IInputRecorderData? InputRecorder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThrottleInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ThrottleInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StrafeInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float StrafeInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float YawInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float PitchInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RollInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float RollInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float FireInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JumpInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float JumpInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProneInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ProneInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoomInputVal: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ZoomInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FireCounterMeasure: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float FireCounterMeasure
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActiveInputRecording: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 1.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float ActiveInputRecording
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoritativeAimingActive: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float AuthoritativeAimingActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoritativeYaw: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float AuthoritativeYaw
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AuthoritativePitch: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float AuthoritativePitch
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialAnimationIndex: 'Float32' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: 0.0 in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		float SpecialAnimationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseUnlocksProfile: 'Boolean' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool UseUnlocksProfile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunAutomatically: 'Boolean' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: true in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool RunAutomatically
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintInputVal: 'Boolean' in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// Default: false in Casablanca, DAI, Havana, NFS12, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		bool SprintInputVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
