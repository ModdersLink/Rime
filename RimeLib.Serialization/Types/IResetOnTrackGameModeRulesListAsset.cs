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
	/// ResetOnTrackGameModeRulesListAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IResetOnTrackGameModeRulesListAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// RulesAssets: 'ResetOnTrackGameModeTypeRulesAsset[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<IResetOnTrackGameModeTypeRulesAsset> RulesAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultSinglePlayerCheckpointGameModeRules: 'ResetOnTrackGameModeRulesAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IResetOnTrackGameModeRulesAsset? DefaultSinglePlayerCheckpointGameModeRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultMultiplayerCheckpointGameModeRules: 'ResetOnTrackGameModeRulesAsset' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IResetOnTrackGameModeRulesAsset? DefaultMultiplayerCheckpointGameModeRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
