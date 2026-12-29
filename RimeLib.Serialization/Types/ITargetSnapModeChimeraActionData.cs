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
	/// TargetSnapModeChimeraActionData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ITargetSnapModeChimeraActionData :
		IModeChimeraActionData
	{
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
		/// LookAtSolver: 'ChimeraLookAtSolverData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraLookAtSolverData? LookAtSolver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssist: 'BeyondAimAssistAsset' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBeyondAimAssistAsset? AimAssist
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

		/// <remarks>
		/// Duration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0.0 in Beyond.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocationType: 'TargetSnapModeChimeraActionLocationType' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 0 in Beyond.<br/>
		/// </remarks>
		TargetSnapModeChimeraActionLocationType LocationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
