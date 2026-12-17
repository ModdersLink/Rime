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

/// <summary>ConeOutputNodeConfigData, in Havana, Warsaw.</summary>
public interface IConeOutputNodeConfigData : IOutputNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	float BleedMaxDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float BleedMinDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Vec3 Direction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HFDampingAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float OutsideGain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float PanSize { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioCurve ReverbAttenuationCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float ReverbGain { get; set; }
}
