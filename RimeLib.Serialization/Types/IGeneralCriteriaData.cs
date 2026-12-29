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
	/// GeneralCriteriaData, declared in Casablanca, Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston.<br/>
	/// </remarks>
	public interface IGeneralCriteriaData :
		ITreeBase,
		IDiceTreeBase
	{
		/// <remarks>
		/// GeneralCounters: 'CriteriaData[]' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		IList<ICriteriaData?> GeneralCounters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
