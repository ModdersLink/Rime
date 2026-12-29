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
	/// SoldierHealthRegenerationAffectorAsset, declared in Casablanca, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Walrus.<br/>
	/// Default of VariableAffectorAsset.Variable: 0 in Casablanca, Walrus.<br/>
	/// </remarks>
	public interface ISoldierHealthRegenerationAffectorAsset :
		IVariableAffectorAsset
	{
		/// <remarks>
		/// RankData: 'SoldierHealthRegenerationAffectorData[]' in Casablanca, Walrus.<br/>
		/// Flags: none in Casablanca, Walrus.<br/>
		/// </remarks>
		IList<ISoldierHealthRegenerationAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
