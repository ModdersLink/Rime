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
	/// LocoControllerAsset, declared in FC25, FC26, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface ILocoControllerAsset :
		IControllerAsset
	{
		/// <summary>
		/// The type of LocoControllerAsset.PriorityDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IPriorityDatabaseAsset?: 'PriorityDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union PriorityDatabaseAssetRefUnion(IAntAsset?, IPriorityDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.TurnContextDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IContextDatabaseAsset?: 'ContextDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union TurnContextDatabaseAssetRefUnion(IAntAsset?, IContextDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.OneOffContextDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IContextDatabaseAsset?: 'ContextDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union OneOffContextDatabaseAssetRefUnion(IAntAsset?, IContextDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.IdleDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IContextDatabaseAsset?: 'ContextDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union IdleDatabaseAssetRefUnion(IAntAsset?, IContextDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.DefaultWarpContextDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IContextDatabaseAsset?: 'ContextDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union DefaultWarpContextDatabaseAssetRefUnion(IAntAsset?, IContextDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.RunCurvesDatabaseAssetRef, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IContextDatabaseAsset?: 'ContextDatabaseAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union RunCurvesDatabaseAssetRefUnion(IAntAsset?, IContextDatabaseAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.BlendMasks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IBlendMaskListAsset?&gt;: 'BlendMaskListAsset[]' from FC25, FC26, Madden25, Madden26.<br/>
		/// IList&lt;IAntAsset?&gt;: 'AntAsset[]' from Morrison.<br/>
		/// </remarks>
		public union BlendMasksUnion(IList<IBlendMaskListAsset?>, IList<IAntAsset?>);

		/// <summary>
		/// The type of LocoControllerAsset.RailtrackPointerAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IPointerAsset?: 'PointerAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union RailtrackPointerAssetUnion(IAntAsset?, IPointerAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.ContextPointerAsset, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IPointerAsset?: 'PointerAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union ContextPointerAssetUnion(IAntAsset?, IPointerAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.ExitOutIdleBlend, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IBlendAsset?: 'BlendAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union ExitOutIdleBlendUnion(IAntAsset?, IBlendAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.ExitToIdleBlend, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26, Morrison.<br/>
		/// IBlendAsset?: 'BlendAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union ExitToIdleBlendUnion(IAntAsset?, IBlendAsset?);

		/// <summary>
		/// The type of LocoControllerAsset.RunWarpConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAntAsset?: 'AntAsset' from FC25, FC26.<br/>
		/// IRunWarpLocoConstantsAsset?: 'RunWarpLocoConstantsAsset' from Madden25, Madden26.<br/>
		/// </remarks>
		public union RunWarpConstantsUnion(IAntAsset?, IRunWarpLocoConstantsAsset?);

		/// <remarks>
		/// PriorityDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'PriorityDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		PriorityDatabaseAssetRefUnion PriorityDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TurnContextDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'ContextDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		TurnContextDatabaseAssetRefUnion TurnContextDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneOffContextDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'ContextDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		OneOffContextDatabaseAssetRefUnion OneOffContextDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdleDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'ContextDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IdleDatabaseAssetRefUnion IdleDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultWarpContextDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'ContextDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		DefaultWarpContextDatabaseAssetRefUnion DefaultWarpContextDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunCurvesDatabaseAssetRef: 'AntAsset' in FC25, FC26, Morrison, 'ContextDatabaseAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RunCurvesDatabaseAssetRefUnion RunCurvesDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendMasks: 'BlendMaskListAsset[]' in FC25, FC26, Madden25, Madden26, 'AntAsset[]' in Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		BlendMasksUnion BlendMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RailtrackPointerAsset: 'AntAsset' in FC25, FC26, Morrison, 'PointerAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		RailtrackPointerAssetUnion RailtrackPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MoveToTargetJobPointerAsset: 'AntAsset' in FC25, FC26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Morrison.<br/>
		/// </remarks>
		IAntAsset? MoveToTargetJobPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContextPointerAsset: 'AntAsset' in FC25, FC26, Morrison, 'PointerAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ContextPointerAssetUnion ContextPointerAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CadenceOverrideAsset: 'AntAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntAsset? CadenceOverrideAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsInWarpAsset: 'AntAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntAsset? IsInWarpAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultIdleBlendTicksGS: 'AntAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntAsset? DefaultIdleBlendTicksGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultRunBlendTicksGS: 'AntAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IAntAsset? DefaultRunBlendTicksGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitFromGameStateAsset: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? InitFromGameStateAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitOutIdleBlend: 'AntAsset' in FC25, FC26, Morrison, 'BlendAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ExitOutIdleBlendUnion ExitOutIdleBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitToIdleBlend: 'AntAsset' in FC25, FC26, Morrison, 'BlendAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		ExitToIdleBlendUnion ExitToIdleBlend
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunAsset: 'RunControllerAsset' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		IRunControllerAsset? RunAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpperBodyDatabaseAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? UpperBodyDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayersControllerAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? LayersControllerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeadStabilizerFloat: 'AntAsset' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? HeadStabilizerFloat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KESSetting: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? KESSetting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RunWarpConstants: 'AntAsset' in FC25, FC26, 'RunWarpLocoConstantsAsset' in Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		RunWarpConstantsUnion RunWarpConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMControllerAssetRef: 'AntAsset' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? PTMControllerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTMGenPathAssetRef: 'AntAsset' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? PTMGenPathAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDAPlanPointerAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GDAPlanPointerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDACurrentMarkerPosePointerAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GDACurrentMarkerPosePointerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDAControllerAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GDAControllerAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GDATrajectoryHistoryAssetRef: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? GDATrajectoryHistoryAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BumbleBerryLimbTagProcessingOptions: 'BumbleBerryLimbTagProcessingOptions' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 1 in FC26.<br/>
		/// </remarks>
		BumbleBerryLimbTagProcessingOptions BumbleBerryLimbTagProcessingOptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UserSupplyInitParam: 'Boolean' in FC25, FC26, Madden25, Madden26, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison, Blittable in FC26, Madden26.<br/>
		/// Default: false in FC26, Madden25, Morrison.<br/>
		/// </remarks>
		bool UserSupplyInitParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomValueAssetRef: 'RandomValueAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IRandomValueAsset? RandomValueAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackTypeEnum: 'GameStateEnumerationAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IGameStateEnumerationAsset? TrackTypeEnum
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinWarpBlendInTicks: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? MinWarpBlendInTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FootPhaseCalculator: 'FootPhaseCalculatorAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IFootPhaseCalculatorAsset? FootPhaseCalculator
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFootPlantOverrideGS: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? EnableFootPlantOverrideGS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnablePTM: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? EnablePTM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTrackTime: 'AntAsset' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IAntAsset? CurrentTrackTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StepDatabaseAssetRef: 'AntAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IAntAsset? StepDatabaseAssetRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
