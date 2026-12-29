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
	/// AISettingsData, declared in Contact, MOHW, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, MOHW, Venice.<br/>
	/// </remarks>
	public interface IAISettingsData :
		IAsset
	{
		/// <summary>
		/// The type of AISettingsData.SoundEnvironmentConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ISoundEnvironmentConstantData?: 'SoundEnvironmentConstantData' from Venice.<br/>
		/// </remarks>
		public union SoundEnvironmentConstantsUnion(IDataContainer?, ISoundEnvironmentConstantData?);

		/// <summary>
		/// The type of AISettingsData.CoverConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ICoverConstantData?: 'CoverConstantData' from Venice.<br/>
		/// </remarks>
		public union CoverConstantsUnion(IDataContainer?, ICoverConstantData?);

		/// <summary>
		/// The type of AISettingsData.DecisionConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IDecisionConstantData?: 'DecisionConstantData' from Venice.<br/>
		/// </remarks>
		public union DecisionConstantsUnion(IDataContainer?, IDecisionConstantData?);

		/// <summary>
		/// The type of AISettingsData.PositionEvaluationConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IPositionEvaluationConstantData?: 'PositionEvaluationConstantData' from Venice.<br/>
		/// </remarks>
		public union PositionEvaluationConstantsUnion(IDataContainer?, IPositionEvaluationConstantData?);

		/// <summary>
		/// The type of AISettingsData.TimingConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// ITimingConstantData?: 'TimingConstantData' from Venice.<br/>
		/// </remarks>
		public union TimingConstantsUnion(IDataContainer?, ITimingConstantData?);

		/// <summary>
		/// The type of AISettingsData.DebugConstants, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IDebugConstantData?: 'DebugConstantData' from Venice.<br/>
		/// </remarks>
		public union DebugConstantsUnion(IDataContainer?, IDebugConstantData?);

		/// <summary>
		/// The type of AISettingsData.DefaultBehaviourTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IBehaviourTemplateData?: 'BehaviourTemplateData' from Venice.<br/>
		/// </remarks>
		public union DefaultBehaviourTemplateUnion(IDataContainer?, IBehaviourTemplateData?);

		/// <summary>
		/// The type of AISettingsData.DefaultVehicleType, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IAIVehicleBehaviourData?: 'AIVehicleBehaviourData' from Venice.<br/>
		/// </remarks>
		public union DefaultVehicleTypeUnion(IDataContainer?, IAIVehicleBehaviourData?);

		/// <remarks>
		/// SoundEnvironmentConstants: 'DataContainer' in MOHW, 'SoundEnvironmentConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		SoundEnvironmentConstantsUnion SoundEnvironmentConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverConstants: 'DataContainer' in MOHW, 'CoverConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		CoverConstantsUnion CoverConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DecisionConstants: 'DataContainer' in MOHW, 'DecisionConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DecisionConstantsUnion DecisionConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PositionEvaluationConstants: 'DataContainer' in MOHW, 'PositionEvaluationConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		PositionEvaluationConstantsUnion PositionEvaluationConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimingConstants: 'DataContainer' in MOHW, 'TimingConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		TimingConstantsUnion TimingConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugConstants: 'DataContainer' in MOHW, 'DebugConstantData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DebugConstantsUnion DebugConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReadinessLevels: 'ReadinessLevels' in MOHW, Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// Default: { Patrol: { MinReactionTime: 0.0, MaxReactionTime: 0.0, ReductionTime: 0.0 }, Ready: { MinReactionTime: 0.0, MaxReactionTime: 0.0, ReductionTime: 0.0 }, Combat: { MinReactionTime: 0.0, MaxReactionTime: 0.0, ReductionTime: 0.0 } } in Venice.<br/>
		/// </remarks>
		IReadinessLevels ReadinessLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBehaviourTemplate: 'DataContainer' in MOHW, 'BehaviourTemplateData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DefaultBehaviourTemplateUnion DefaultBehaviourTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVehicleType: 'DataContainer' in MOHW, 'AIVehicleBehaviourData' in Venice.<br/>
		/// Flags: none in MOHW, Venice.<br/>
		/// </remarks>
		DefaultVehicleTypeUnion DefaultVehicleType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimingConstants: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? AimingConstants
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponCadenceSettings: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? WeaponCadenceSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
