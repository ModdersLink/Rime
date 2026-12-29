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
	/// ActivityFeedPosts, declared in Incom, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Whiteshark.<br/>
	/// </remarks>
	public interface IActivityFeedPosts :
		ITreeBase
	{
		/// <remarks>
		/// HonorPosts: 'ActivityFeedHonorCompleted[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<IActivityFeedHonorCompleted?> HonorPosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AwardPosts: 'ActivityFeedAwardsCompleted[]' in Incom, Whiteshark.<br/>
		/// Flags: none in Incom, Whiteshark.<br/>
		/// </remarks>
		IList<IActivityFeedAwardsCompleted?> AwardPosts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
