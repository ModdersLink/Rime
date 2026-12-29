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
	/// MatchmakingTeamMinSizeRule, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana.<br/>
	/// </remarks>
	public interface IMatchmakingTeamMinSizeRule
	{
		/// <remarks>
		/// TeamMinSize: 'UInt32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0 in Havana.<br/>
		/// </remarks>
		uint TeamMinSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RangeOffsetListName: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "requireExactMatch" in Havana.<br/>
		/// </remarks>
		string RangeOffsetListName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
