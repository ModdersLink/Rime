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
	/// GolfAIClubAdjustmentComponentData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Talladega.<br/>
	/// </remarks>
	public interface IGolfAIClubAdjustmentComponentData :
		IGolfAIShotAdjustmentComponentData
	{
		/// <remarks>
		/// GolfBagData: 'GolfBagData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { HoleOutVFX: { DoubleBogey: { EffectName: "" }, HoleInOne: { EffectName: "" }, Bogey: { EffectName: "" }, Birdie: { EffectName: "" }, Albatross: { EffectName: "" }, Eagle: { EffectName: "" }, Par: { EffectName: "" } }, Ball: { Skin: { SkinName: "" }, Marker: { SkinName: "" }, Trail: { EffectName: "" }, Blueprint: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } }, PutterVisualData: { GripName: "", HeadName: "", ShaftName: "" }, ClubSwing: { Trail: { EffectName: "" }, Impact: { EffectName: "" } }, Bag: null, Clubs: null } in Talladega.<br/>
		/// </remarks>
		IGolfBagData GolfBagData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GolferShotTrajectory: 'ShotTrajectory' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 0 in Talladega.<br/>
		/// </remarks>
		ShotTrajectory GolferShotTrajectory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
