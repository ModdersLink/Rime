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
	/// BFUIScoreLogConfigAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUIScoreLogConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ScoreLogConfig: 'BFUIScoreLogConfig' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DefaultColorValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, SquadColorValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, EnemyColorValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, TeamColorValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, IntColorValue: { RawColor: { X: 1.0, Y: 1.0, Z: 1.0 }, SelectedColorId: "", Asset: null, AccessibleAsset: null }, TargetsDisplayDelayInSeconds: 0.2, ScoreInterpolationTimeInSeconds: 0.3, MaxNumberOfTargets: 1, ScoreLogDisplayDurationInSeconds: 3.0, AccoladesDisplayDurationInSeconds: 3.0, IconsDisplayDelayInSeconds: 0.2, MaxNumberOfIcons: 128, EventsDisplayDurationInSeconds: 3.0, AccoladesDisplayDelayInSeconds: 0.2, IconsDisplayDurationInSeconds: 3.0, _field_0x028341bd: 0.0, MaxNumberOfAccolades: 5, _field_0xec2b2d82: 0.0, TargetsDisplayDurationInSeconds: 3.0, EventsDisplayDelayInSeconds: 0.2, MaxNumberOfEvents: 3, _field_0x743cba8e: false, ResetScoreInterpolationTimeOnNewScore: true } in Glacier.<br/>
		/// </remarks>
		IBFUIScoreLogConfig ScoreLogConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScoreLogDataBinding: 'DiceDataBindingDefinitionAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionAsset? ScoreLogDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
