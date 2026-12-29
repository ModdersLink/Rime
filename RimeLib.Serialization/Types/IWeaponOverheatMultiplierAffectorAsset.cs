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
	/// WeaponOverheatMultiplierAffectorAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// Default of AffectorAsset.StackingPolicy: 2 in Walrus.<br/>
	/// </remarks>
	public interface IWeaponOverheatMultiplierAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// RankData: 'WeaponOverheatMultiplierAffectorData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IWeaponOverheatMultiplierAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
