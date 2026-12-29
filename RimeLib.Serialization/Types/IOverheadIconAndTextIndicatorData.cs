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
	/// OverheadIconAndTextIndicatorData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of FootballIndicatorData.IndicatorType: 4 in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IOverheadIconAndTextIndicatorData :
		IIconIndicatorData
	{
		/// <remarks>
		/// AdditionalIconArrayIndexes: 'Int32[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<int> AdditionalIconArrayIndexes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdditionalIconArraySelections: 'IndicatorIconArraySelectorEnum[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IndicatorIconArraySelectorEnum> AdditionalIconArraySelections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DynamicTextString: 'CString' in Madden25, Madden26.<br/>
		/// Flags: LayoutImmutable in Madden25, none in Madden26.<br/>
		/// Default: "" in Madden25, Madden26.<br/>
		/// </remarks>
		string DynamicTextString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AbilityMeterData: 'MaddenAbilityMeterData' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { AbilityMeterEffect: 0, MaxAbilityMeterPips: 0, CurAbilityMeterPips: 0, ShowAbilityMeter: false } in Madden25, Madden26.<br/>
		/// </remarks>
		IMaddenAbilityMeterData AbilityMeterData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IndicatorMode: 'OverheadIndicatorModeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		OverheadIndicatorModeEnum IndicatorMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FeedbackType: 'IndicatorFeedbackTypeEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		IndicatorFeedbackTypeEnum FeedbackType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
