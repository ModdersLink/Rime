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
	/// ActivityFeedAwardsCompleted, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IActivityFeedAwardsCompleted :
		IActivityFeedNode
	{
		/// <remarks>
		/// Awards: 'AwardData[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<IAwardData?> Awards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Targets: 'Int32[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<int> Targets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
