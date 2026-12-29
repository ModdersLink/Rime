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
	/// HealingAffectorAsset, declared in Casablanca, Glacier, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IHealingAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// RankData: 'HealingAffectorData[]' in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Walrus.<br/>
		/// </remarks>
		IList<IHealingAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
