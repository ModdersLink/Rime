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

/// <summary>EffectSystemSettings, in Warsaw.</summary>
public interface IEffectSystemSettings : IDataContainer
{
	/// <summary>In Warsaw.</summary>
	QualityLevel EffectQualityLevel { get; set; }
	/// <summary>In Warsaw.</summary>
	bool EnterLevelDisableEffectEnable { get; set; }
}
