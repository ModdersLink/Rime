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
	/// RelativeIKSceneOp, declared in FC25, FC26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Morrison.<br/>
	/// </remarks>
	public interface IRelativeIKSceneOp :
		ISceneOpAsset
	{
		/// <remarks>
		/// JointToEffectorRigOpList: 'RigOpListAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRigOpListAsset? JointToEffectorRigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HipsIKRigOpList: 'RigOpListAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRigOpListAsset? HipsIKRigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoreIKRigOpList: 'RigOpListAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRigOpListAsset? CoreIKRigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LimbsIKRigOpList: 'RigOpListAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IRigOpListAsset? LimbsIKRigOpList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialHeight: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? InitialHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsTrajectoryModified: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? IsTrajectoryModified
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousTranslation: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? PreviousTranslation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamTarget: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? DCamTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamHeightDiffFromAvg: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? DCamHeightDiffFromAvg
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamTargetAnimatableReachScale: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? DCamTargetAnimatableReachScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitParams: 'RigOpListUpdateInitParamsAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IRigOpListUpdateInitParamsAsset? InitParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhikReachForceWeight: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.75 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float PhikReachForceWeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhikBiasMinDist: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 2.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float PhikBiasMinDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PhikBiasMaxDist: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 4.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float PhikBiasMaxDist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightTolerance: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float HeightTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugLineScale: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 1.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float DebugLineScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamMinDistThreshold: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 20.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float DCamMinDistThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamMaxDistThreshold: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 50.0 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float DCamMaxDistThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamGlobalReachScale: 'Float32' in FC25, FC26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Morrison, Blittable in FC26.<br/>
		/// Default: 0.75 in FC25, FC26, Morrison.<br/>
		/// </remarks>
		float DCamGlobalReachScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
