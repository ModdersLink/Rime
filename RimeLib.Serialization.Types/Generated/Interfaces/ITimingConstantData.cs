///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>TimingConstantData, in Venice.</summary>
public interface ITimingConstantData : IAsset
{
	/// <summary>In Venice.</summary>
	RefArray<IBotPriorityConfigData> PriorityClasses { get; set; }
	/// <summary>In Venice.</summary>
	ISubsystemTimingConfigData SubsystemTimeParts { get; set; }
	/// <summary>In Venice.</summary>
	float UpdateTimePerFrame { get; set; }
}
