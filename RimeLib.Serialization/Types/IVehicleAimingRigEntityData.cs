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
	/// VehicleAimingRigEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVehicleAimingRigEntityData :
		IAimingRigEntityData
	{
		/// <remarks>
		/// YawBoomOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 YawBoomOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoomOffset: 'Vec3' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier.<br/>
		/// </remarks>
		IVec3 PitchBoomOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoneId: 'ExpressionBoneId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SkeletonID: null, Bone: null } in Glacier.<br/>
		/// </remarks>
		IExpressionBoneId PitchBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// YawBoneId: 'ExpressionBoneId' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { SkeletonID: null, Bone: null } in Glacier.<br/>
		/// </remarks>
		IExpressionBoneId YawBoneId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PitchBoneIds: 'ExpressionBoneId[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IExpressionBoneId> PitchBoneIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PivotTransform: 'EntityAttachData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IEntityAttachData? PivotTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xa1b46aeb: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0xa1b46aeb
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimerDrivesAimingSkeleton: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool AimerDrivesAimingSkeleton
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
