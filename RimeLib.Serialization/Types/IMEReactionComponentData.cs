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
	/// MEReactionComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEReactionComponentData :
		IBWReactionComponentData
	{
		/// <remarks>
		/// DeathReactionRef: 'BWCSMReactionTypeRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in Contact.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef DeathReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionRef: 'BWCSMReactionTypeRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in Contact.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef HitReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldedHitReactionRef: 'BWCSMReactionTypeRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in Contact.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef ShieldedHitReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldBreakReactionRef: 'BWCSMReactionTypeRef' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { ReactionNameHash: 0, DestructibleDamage: 0.0 } in Contact.<br/>
		/// </remarks>
		IBWCSMReactionTypeRef ShieldBreakReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
