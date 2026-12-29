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
	/// HealthThresholdGameEffectSet, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IHealthThresholdGameEffectSet :
		IDataContainer
	{
		/// <remarks>
		/// Effects: 'GameEffectBlueprintReference[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<IGameEffectBlueprintReference> Effects
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Application: 'HealthThresholdEffectBehavior' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0 in Beyond, Morrison.<br/>
		/// </remarks>
		HealthThresholdEffectBehavior Application
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Threshold: 'Float32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 0.5 in Beyond, Morrison.<br/>
		/// </remarks>
		float Threshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
