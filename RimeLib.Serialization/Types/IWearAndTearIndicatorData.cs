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
	/// WearAndTearIndicatorData, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// Default of FootballIndicatorData.IndicatorType: 30 in Madden25, 28 in Madden26.<br/>
	/// </remarks>
	public interface IWearAndTearIndicatorData :
		IFootballIndicatorData
	{
		/// <remarks>
		/// HealthValue: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float HealthValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MostInjuredBodyPart: 'InjuryExpandedBodyPart' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0 in Madden25, Madden26.<br/>
		/// </remarks>
		InjuryExpandedBodyPart MostInjuredBodyPart
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
