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
	/// BWCSMAction_ApplyReaction, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IBWCSMAction_ApplyReaction :
		IBWCSMAction
	{
		/// <remarks>
		/// ReactionTypeRef: 'BWCSMReactionTypeRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in Contact.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef ReactionTypeRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceComputation: 'Delegate_float' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// Default: { TargetScript: null, arguments: null, DefaultValue: 0.0 } in DAI.<br/>
		/// </remarks>
		IDelegate_float ForceComputation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionType: 'BWCSMReactionTypeRef' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in DAI.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef ReactionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
