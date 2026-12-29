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
	/// BWCSMAction_ApplyOverrideReactionSet, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyOverrideReactionSet :
		IBWCSMAction
	{
		/// <remarks>
		/// OverrideReactionType: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: -1 in Contact, DAI.<br/>
		/// </remarks>
		int OverrideReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideReactionSet: 'BWCSMReactionOverrideSet' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IBWCSMReactionOverrideSet? OverrideReactionSet
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
