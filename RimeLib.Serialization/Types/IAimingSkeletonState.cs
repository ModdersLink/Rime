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
	/// AimingSkeletonState, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IAimingSkeletonState
	{
		/// <remarks>
		/// EntitySpace: 'AimingEntitySpace' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { EntitySpaceTransform: { Value: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep2: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep5: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep4: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep1: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep3: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, NumSubsteps: 0 }, HasEntitySpace: false } in Glacier.<br/>
		/// </remarks>
		IAimingEntitySpace EntitySpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPivotTransform: 'LinearTransformWithSubSteps' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep2: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep5: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep4: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep1: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep3: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, NumSubsteps: 0 } in Glacier.<br/>
		/// </remarks>
		ILinearTransformWithSubSteps AimPivotTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalAimPivot: 'LinearTransformWithSubSteps' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep2: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep5: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep4: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep1: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, SubStep3: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } }, NumSubsteps: 0 } in Glacier.<br/>
		/// </remarks>
		ILinearTransformWithSubSteps LocalAimPivot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetFromPivotWS: 'Vec3WithSubSteps' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep2: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep5: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep4: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep1: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep3: { X: 0.0, Y: 0.0, Z: 0.0 }, NumSubsteps: 0 } in Glacier.<br/>
		/// </remarks>
		IVec3WithSubSteps OffsetFromPivotWS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PivotOffsetFromRoot: 'Vec3WithSubSteps' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep2: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep5: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep4: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep1: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep3: { X: 0.0, Y: 0.0, Z: 0.0 }, NumSubsteps: 0 } in Glacier.<br/>
		/// </remarks>
		IVec3WithSubSteps PivotOffsetFromRoot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimPivotTransformBase: 'Vec3WithSubSteps' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Value: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep2: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep5: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep4: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep1: { X: 0.0, Y: 0.0, Z: 0.0 }, SubStep3: { X: 0.0, Y: 0.0, Z: 0.0 }, NumSubsteps: 0 } in Glacier.<br/>
		/// </remarks>
		IVec3WithSubSteps AimPivotTransformBase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoomOffsetTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform PitchBoomOffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawBoomOffsetTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform YawBoomOffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingEntryId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint AimingEntryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrientationRelativeToEntitySpace: 'Boolean' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Glacier, Kingston.<br/>
		/// </remarks>
		bool OrientationRelativeToEntitySpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EntitySpaceTransform: 'LinearTransform' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform EntitySpaceTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PivotTransform: 'LinearTransform' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform PivotTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocalPivotTransform: 'LinearTransform' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform LocalPivotTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xfcbbb92b: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0xfcbbb92b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xf27e125e: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool _field_0xf27e125e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasEntitySpace: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool HasEntitySpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
