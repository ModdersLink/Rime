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
	/// PamSocialPlayLevelDescriptionComponent, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamSocialPlayLevelDescriptionComponent :
		ILevelDescriptionComponent
	{
		/// <remarks>
		/// TagDefinitions: 'PamPlayerTagsDefinitionAsset' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IPamPlayerTagsDefinitionAsset? TagDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NamedChallenges: 'PamNamedChallengeDatabaseEntry[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IPamNamedChallengeDatabaseEntry> NamedChallenges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
