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
	/// AITailoredRubberBandingDataAsset, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur.<br/>
	/// </remarks>
	public interface IAITailoredRubberBandingDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// PersonalityDataForEvent: 'RivalAIData' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRivalAIData? PersonalityDataForEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RubberBandsForEvent: 'RubberBandsCollection' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IRubberBandsCollection? RubberBandsForEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
