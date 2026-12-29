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
	/// ListenTrigger_QuarterTimeLeftUpdated, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of ListenTrigger.ListenTriggerType: 109 in Madden25, 105 in Madden26.<br/>
	/// </remarks>
	public interface IListenTrigger_QuarterTimeLeftUpdated :
		IListenTrigger
	{
		/// <remarks>
		/// ComparisonType: 'ComparisonsTimerEnum' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		ComparisonsTimerEnum ComparisonType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ThresholdValue: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float ThresholdValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
