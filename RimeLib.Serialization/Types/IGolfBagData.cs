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
	/// GolfBagData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfBagData
	{
		/// <remarks>
		/// HoleOutVFX: 'GolfHoleOutVFXData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { DoubleBogey: { EffectName: "" }, HoleInOne: { EffectName: "" }, Bogey: { EffectName: "" }, Birdie: { EffectName: "" }, Albatross: { EffectName: "" }, Eagle: { EffectName: "" }, Par: { EffectName: "" } } in Talladega.<br/>
		/// </remarks>
		IGolfHoleOutVFXData HoleOutVFX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ball: 'GolfBallData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Skin: { SkinName: "" }, Marker: { SkinName: "" }, Trail: { EffectName: "" }, Blueprint: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } } in Talladega.<br/>
		/// </remarks>
		IGolfBallData Ball
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PutterVisualData: 'GolfClubVisualData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { GripName: "", HeadName: "", ShaftName: "" } in Talladega.<br/>
		/// </remarks>
		IGolfClubVisualData PutterVisualData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubSwing: 'GolfClubSwingVFXData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Trail: { EffectName: "" }, Impact: { EffectName: "" } } in Talladega.<br/>
		/// </remarks>
		IGolfClubSwingVFXData ClubSwing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bag: 'CString[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<string> Bag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clubs: 'GolfClubData[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfClubData> Clubs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
