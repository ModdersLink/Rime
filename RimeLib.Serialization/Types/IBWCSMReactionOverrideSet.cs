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
	/// BWCSMReactionOverrideSet, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMReactionOverrideSet :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of BWCSMReactionOverrideSet.ReactionPriority, which differs between games.
		/// </summary>
		/// <remarks>
		/// BWCSMReactionPriority: 'BWCSMReactionPriority' from Contact.<br/>
		/// int: 'Int32' from DAI.<br/>
		/// </remarks>
		public union ReactionPriorityUnion(BWCSMReactionPriority, int);

		/// <remarks>
		/// ReactionPriority: 'BWCSMReactionPriority' in Contact, 'Int32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		ReactionPriorityUnion ReactionPriority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReactionSet: 'BWCSMReactionSet' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IBWCSMReactionSet? OverrideReactionSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
