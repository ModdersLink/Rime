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
	/// PhysicalPlayAssetsInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IPhysicalPlayAssetsInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of PhysicalPlayAssetsInterface.PullAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union PullAssetsUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// Common: 'PhysicalPlayAssetsCommonInterface' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPhysicalPlayAssetsCommonInterface? Common
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PullAssets: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		PullAssetsUnion PullAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactionDatabase: 'ContextDatabaseAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IContextDatabaseAsset? ReactionDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PushPullDatabase: 'ContextDatabaseAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IContextDatabaseAsset? PushPullDatabase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LocoPhysicalType: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? LocoPhysicalType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NPTMHeaderScenario: 'ScenarioAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioAsset? NPTMHeaderScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NPTMHeaderScenarioRequester: 'ScenarioRequesterAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? NPTMHeaderScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GKInteractionScenario: 'ScenarioAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioAsset? GKInteractionScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GKInteractionScenarioRequester: 'ScenarioRequesterAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? GKInteractionScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldIntractionScenario: 'ScenarioAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioAsset? ShieldIntractionScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldIntractionScenarioRequester: 'ScenarioRequesterAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? ShieldIntractionScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDribbleShieldScenario: 'ScenarioAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioAsset? SprintDribbleShieldScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SprintDribbleShieldScenarioRequester: 'ScenarioRequesterAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? SprintDribbleShieldScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfessionalFoulScenario: 'ScenarioAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioAsset? ProfessionalFoulScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProfessionalFoulScenarioRequester: 'ScenarioRequesterAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? ProfessionalFoulScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'PhysicalPlayAssetsInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPhysicalPlayAssetsInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContestedBoxOutScenario: 'ScenarioAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IScenarioAsset? ContestedBoxOutScenario
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContestedBoxOutScenarioRequester: 'ScenarioRequesterAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IScenarioRequesterAsset? ContestedBoxOutScenarioRequester
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
