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
	/// BeyondAimAssistChimeraBehaviorData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBeyondAimAssistChimeraBehaviorData :
		IChimeraBehaviorData
	{
		/// <remarks>
		/// PitchInput: 'ChimeraInputData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInputData? PitchInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtData: 'ChimeraLookAtData' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { LookAtVector: { x: 0.0, y: 0.0, z: 0.0 }, IterationCount: 2, AngleTolerance: 5.0, LookAtType: 0, MaximumRotationAngle: 360.0 } in Beyond.<br/>
		/// </remarks>
		IChimeraLookAtData LookAtData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Trackable: 'TrackableChimeraInterfaceData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		ITrackableChimeraInterfaceData? Trackable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawInput: 'ChimeraInputData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInputData? YawInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LookAtSolver: 'ChimeraLookAtSolverData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraLookAtSolverData? LookAtSolver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rotation: 'RotationChimeraInterfaceData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IRotationChimeraInterfaceData? Rotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssistHelper: 'ChimeraAimAssistHelperData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraAimAssistHelperData? AimAssistHelper
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
