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
	/// PlayerAbilityCustomization, declared in Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston, Walrus.<br/>
	/// </remarks>
	public interface IPlayerAbilityCustomization :
		IOwnedDataContainerPolicyAsset,
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of PlayerAbilityCustomization.Emotes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPlayerAbilityAssetBase?&gt;: 'PlayerAbilityAssetBase[]' from Kingston.<br/>
		/// IList&lt;IEmoteAsset?&gt;: 'EmoteAsset[]' from Walrus.<br/>
		/// </remarks>
		public union EmotesUnion(IList<IPlayerAbilityAssetBase?>, IList<IEmoteAsset?>);

		/// <summary>
		/// The type of PlayerAbilityCustomization.DefaultAbilities, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IPlayerAbilityAssetBase?&gt;: 'PlayerAbilityAssetBase[]' from Kingston.<br/>
		/// IList&lt;IPlayerAbilityAsset?&gt;: 'PlayerAbilityAsset[]' from Walrus.<br/>
		/// </remarks>
		public union DefaultAbilitiesUnion(IList<IPlayerAbilityAssetBase?>, IList<IPlayerAbilityAsset?>);

		/// <remarks>
		/// Emotes: 'PlayerAbilityAssetBase[]' in Kingston, 'EmoteAsset[]' in Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		EmotesUnion Emotes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllAbilities: 'PlayerAbilityCollection' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IPlayerAbilityCollection? AllAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityBlockingRules: 'PlayerAbilityCustomizeBlockingRuleBase[]' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityCustomizeBlockingRuleBase?> AbilityBlockingRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultAbilities: 'PlayerAbilityAssetBase[]' in Kingston, 'PlayerAbilityAsset[]' in Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		DefaultAbilitiesUnion DefaultAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VictoryPoses: 'PlayerAbilityAssetBase[]' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityAssetBase?> VictoryPoses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableAbilities: 'PlayerAbilityCollection' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IPlayerAbilityCollection? AvailableAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalAbilities: 'PlayerAbilityAssetBase[]' in Kingston, Walrus.<br/>
		/// Flags: none in Kingston, Walrus.<br/>
		/// </remarks>
		IList<IPlayerAbilityAssetBase?> AdditionalAbilities
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc74c01d1: '_type_0xa8c9a39a[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<I_type_0xa8c9a39a> _field_0xc74c01d1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceLines: 'VoiceLineAsset[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IVoiceLineAsset?> VoiceLines
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
