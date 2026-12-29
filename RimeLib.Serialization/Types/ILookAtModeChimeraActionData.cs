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
	/// LookAtModeChimeraActionData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface ILookAtModeChimeraActionData :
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
		/// IsDone: 'BoolProxyWriterChimeraValueData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IBoolProxyWriterChimeraValueData? IsDone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Interpolator: 'ChimeraInterpolatorData' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IChimeraInterpolatorData? Interpolator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopInputs: 'ChimeraInputData[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IChimeraInputData?> StopInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: 5.0 in Beyond.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StopOnSuccess: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool StopOnSuccess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Infinite: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool Infinite
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
