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
	/// UCCAssetsCommonInterface, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IUCCAssetsCommonInterface :
		IAntAsset
	{
		/// <summary>
		/// The type of UCCAssetsCommonInterface.GameStateAssetsList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union GameStateAssetsListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of UCCAssetsCommonInterface.SignalsList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union SignalsListUnion(Void, IAssetListAsset?);

		/// <summary>
		/// The type of UCCAssetsCommonInterface.GroupCelebTrackGameStateList, which differs between games.
		/// </summary>
		/// <remarks>
		/// Void: 'Void' from FC25.<br/>
		/// IAssetListAsset?: 'AssetListAsset' from FC26.<br/>
		/// </remarks>
		public union GroupCelebTrackGameStateListUnion(Void, IAssetListAsset?);

		/// <remarks>
		/// UCCSignalSceneOp: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? UCCSignalSceneOp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBroadcaster: 'StateFlowControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IStateFlowControllerAsset? DefaultBroadcaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultReceiver: 'StateFlowControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IStateFlowControllerAsset? DefaultReceiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndMoveWindowBranchType: 'BranchTypeAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBranchTypeAsset? EndMoveWindowBranchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndBranchType: 'BranchTypeAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBranchTypeAsset? EndBranchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default2BranchType: 'BranchTypeAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBranchTypeAsset? Default2BranchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupCelebrationWindowBranchType: 'BranchTypeAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBranchTypeAsset? GroupCelebrationWindowBranchType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GSIsStanding: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? GSIsStanding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BankPointer: 'BankPointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IBankPointerAsset? BankPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIsInvisible: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? PlayerIsInvisible
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerIsInvisibleSignal: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? PlayerIsInvisibleSignal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumFMCDFinishingMove: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? EnumFMCDFinishingMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunStyleEnumerationGameState: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? RunStyleEnumerationGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HoldR2Signal: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? HoldR2Signal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotHoldR2Signal: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? NotHoldR2Signal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChaserShouldSupport: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ChaserShouldSupport
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerRelAngleToOrigin: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? PlayerRelAngleToOrigin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsUserControlled: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? IsUserControlled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TerminatingSignalGoalMG: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? TerminatingSignalGoalMG
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableToPickupBall: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? AvailableToPickupBall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnumPlayerHoldingBall: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? EnumPlayerHoldingBall
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionBroadcast: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? InteractionBroadcast
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionHelpPlayerUp: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? InteractionHelpPlayerUp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionHoldPlayerBack: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? InteractionHoldPlayerBack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MultiUCCBallReceiver: 'StateFlowControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IStateFlowControllerAsset? MultiUCCBallReceiver
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateAssetsList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		GameStateAssetsListUnion GameStateAssetsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateAssetsIndices: 'UCCAssetsCommonInterfaceConsts' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IUCCAssetsCommonInterfaceConsts? GameStateAssetsIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableFinishingMoves: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? DisableFinishingMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Speed: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Speed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Intensity: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Intensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextualCelebrationType: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ContextualCelebrationType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextualCornerCelebID: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ContextualCornerCelebID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishingMoveAvailableDistance: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? FinishingMoveAvailableDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishingMoveRandomVal: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? FinishingMoveRandomVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TwoPlayerCelebrationRandomVal: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? TwoPlayerCelebrationRandomVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThirdManCelebrationRandomVal: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ThirdManCelebrationRandomVal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextualCelebTargetDistance: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ContextualCelebTargetDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinCDBScore: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? MinCDBScore
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubsIdlePolicy: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? SubsIdlePolicy
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubsIdleIndex: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? SubsIdleIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StadiumSize: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? StadiumSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAvoidanceInteractions: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? DisableAvoidanceInteractions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidBL: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidBL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidBR: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidBR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidFCL: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidFCL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidFCR: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidFCR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidFR: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidFR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidFL: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidFL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidSR: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidSR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvoidSL: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? AvoidSL
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UCCAnimId: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? UCCAnimId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviewUCC: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? PreviewUCC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RIKEnumTrackSelect: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? RIKEnumTrackSelect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdboardAnimatable: 'AnimatableAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAnimatableAsset? AdboardAnimatable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdboardActor: 'ActorAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IActorAsset? AdboardActor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdboardRIKTrack: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? AdboardRIKTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnlockableInterface: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? UnlockableInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UCCState: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? UCCState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimLaunchedCallbackInterface: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? AnimLaunchedCallbackInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdboardHeight: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? AdboardHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunChase: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? RunChase
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateFlowMirror: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? StateFlowMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GCId: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? GCId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GCIdAsset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GCIdAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SetupFinishingMove: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? SetupFinishingMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivateFinishingMove: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ActivateFinishingMove
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoryPersonality: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? StoryPersonality
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StoryNarative: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? StoryNarative
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIn2PInteractionWindow: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? IsIn2PInteractionWindow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsIn2PInteractionWindowAsset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? IsIn2PInteractionWindowAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AvailableToInteract: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? AvailableToInteract
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable2PCelebrationsFromLoco: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Disable2PCelebrationsFromLoco
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FinishingMoveAttributes: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? FinishingMoveAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalsList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		SignalsListUnion SignalsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SignalsMask: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? SignalsMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CelebrationsCDB: 'ContextDatabaseAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IContextDatabaseAsset? CelebrationsCDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CelebrationsChooserVT: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? CelebrationsChooserVT
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsBroadcaster: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? IsBroadcaster
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SSFStateFlow: 'StateFlowControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IStateFlowControllerAsset? SSFStateFlow
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextualCelebrationsCDB: 'ContextDatabaseAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IContextDatabaseAsset? ContextualCelebrationsCDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SFMirror: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? SFMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableAdboardHitTest: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? DisableAdboardHitTest
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Disable3rdManCelebrations: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Disable3rdManCelebrations
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SFNotMirror: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? SFNotMirror
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupCelebTrackGameStateList: 'Void' in FC25, 'AssetListAsset' in FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		GroupCelebTrackGameStateListUnion GroupCelebTrackGameStateList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupCelebTrackSelectGS: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? GroupCelebTrackSelectGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DCamAnimatableID: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? DCamAnimatableID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FailedSig: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? FailedSig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BallAnimID: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? BallAnimID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScenarioHeightDiff: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ScenarioHeightDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Context: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Context
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CelebRef: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? CelebRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Online: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? Online
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OnlineAsset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? OnlineAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActivatePtmTurns: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ActivatePtmTurns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnsNode: 'StateFlowNodeControllerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IStateFlowNodeControllerAsset? TurnsNode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnType: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? TurnType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAttributes: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? PlayerAttributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UCCType: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? UCCType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitLoco: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ExitLoco
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitLocoActive: 'LayoutValueAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? ExitLocoActive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DIGameStatesAsset: 'UCCAssetsCommonInterfaceGameStatesAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IUCCAssetsCommonInterfaceGameStatesAsset? DIGameStatesAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TeamSide: 'LayoutValueAsset' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		ILayoutValueAsset? TeamSide
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
