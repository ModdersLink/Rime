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
	/// CaddieData, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface ICaddieData
	{
		/// <remarks>
		/// Likeness: 'CaddieLikeness' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { HairColor: { HairRootColor: { x: 0.0, y: 0.0, z: 1.0 }, HairTipColor: { x: 0.0, y: 1.0, z: 0.0 } }, LikenessItemNames: null } in Talladega.<br/>
		/// </remarks>
		ICaddieLikeness Likeness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnforcedOutfit: 'CaddieOutfitData' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { OutfitItemNames: null } in Talladega.<br/>
		/// </remarks>
		ICaddieOutfitData EnforcedOutfit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Outfits: 'CaddieOutfits' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// Default: { Outfits: null } in Talladega.<br/>
		/// </remarks>
		ICaddieOutfits Outfits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
