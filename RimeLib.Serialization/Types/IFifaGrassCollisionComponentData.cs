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
	/// FifaGrassCollisionComponentData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaGrassCollisionComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// BonePairs: 'ColliderBonePairing[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IColliderBonePairing> BonePairs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WearBoneIndices: 'FifaGrassWearColliderBoneIndices' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { LeftForeArm: 0, LeftHandMiddleEnd: 0, LeftFoot: 0, Hips: 0, RightUpLeg: 0, RightShoulder: 0, RightFootEnd: 0, RightHandMiddleEnd: 0, RightLeg: 0, LeftUpLeg: 0, LeftFootEnd: 0, LeftShoulder: 0, RightHand: 0, RightForeArm: 0, RightFoot: 0, LeftLeg: 0, LeftHand: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IFifaGrassWearColliderBoneIndices WearBoneIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGoalie: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsGoalie
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
