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
	/// EventReactionParamData, declared in Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus.<br/>
	/// </remarks>
	public interface IEventReactionParamData :
		ILocomotionParamBlock
	{
		/// <remarks>
		/// ReactionBinding: 'CreatureReactionBinding' in Incom, Walrus.<br/>
		/// Flags: Blittable in Incom, Walrus.<br/>
		/// Default: { ReactionTrigger: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReactionFromStop: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReactionEventType: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Incom, Walrus.<br/>
		/// </remarks>
		ICreatureReactionBinding ReactionBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
