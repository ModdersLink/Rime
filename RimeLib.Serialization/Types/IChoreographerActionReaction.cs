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
	/// ChoreographerActionReaction, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IChoreographerActionReaction :
		IReactionAsset
	{
		/// <remarks>
		/// ActionTags: 'ChoreographerActionTagList' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// Default: { Tags: null } in Beyond.<br/>
		/// </remarks>
		IChoreographerActionTagList ActionTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
