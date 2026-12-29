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
	/// MEReactionsComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IMEReactionsComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// Reactions: 'MECSMReactionSetChooser[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IMECSMReactionSetChooser> Reactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HitReactionRef: 'MECSMReactionTypeRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { GuidHash: 0, ReactionChance: null } in Contact.<br/>
		/// </remarks>
		IMECSMReactionTypeRef HitReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NearMissReactionRef: 'MECSMReactionTypeRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { GuidHash: 0, ReactionChance: null } in Contact.<br/>
		/// </remarks>
		IMECSMReactionTypeRef NearMissReactionRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionPartMappings: 'MEReactionsPartMappings' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IMEReactionsPartMappings? ReactionPartMappings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionsAntBindings: 'MEReactionsAntBinding' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { FlinchAmplitudeBinding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, AngleFromFrontBinding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, BodyPartHitBinding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, ReactionAmplitudeBinding: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Contact.<br/>
		/// </remarks>
		IMEReactionsAntBinding ReactionsAntBindings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
