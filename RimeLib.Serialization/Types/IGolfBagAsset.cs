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
	/// GolfBagAsset, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolfBagAsset
	{
		/// <remarks>
		/// HoleOutVFX: 'GolfHoleOutVFXAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { DoubleBogey: { Effect: null }, HoleInOne: { Effect: null }, Bogey: { Effect: null }, Birdie: { Effect: null }, Albatross: { Effect: null }, Eagle: { Effect: null }, Par: { Effect: null } } in Talladega.<br/>
		/// </remarks>
		IGolfHoleOutVFXAsset HoleOutVFX
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ball: 'GolfBallAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Skin: { SkinItem: null }, Marker: { SkinItem: null }, Trail: { Effect: null }, Blueprint: { ClubTypeRecoveryId: 1.0, Control: 100.0, Power: 100.0, Accuracy: 100.0, Recovery: 100.0, IsRecoveryBoostShotType: false } } in Talladega.<br/>
		/// </remarks>
		IGolfBallAsset Ball
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PutterVisualAsset: 'GolfClubVisualAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { GripItem: null, HeadItem: null, ShaftItem: null } in Talladega.<br/>
		/// </remarks>
		IGolfClubVisualAsset PutterVisualAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClubSwing: 'GolfClubSwingVFXAsset' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Trail: { Effect: null }, Impact: { Effect: null } } in Talladega.<br/>
		/// </remarks>
		IGolfClubSwingVFXAsset ClubSwing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Bag: 'FusionItem[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IFusionItem?> Bag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Clubs: 'GolfClubAsset[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IGolfClubAsset> Clubs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
