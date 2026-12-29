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
	/// AffectorImmunityAffectorAsset, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IAffectorImmunityAffectorAsset :
		IAffectorAsset
	{
		/// <remarks>
		/// RankData: 'AffectorImmunityAffectorData[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IAffectorImmunityAffectorData> RankData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
