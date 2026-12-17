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

/// <summary>OutputNodeConfigData, in Havana, Warsaw.</summary>
public interface IOutputNodeConfigData : IAudioGraphNodeConfigData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioCurve AttenuationCurve { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EnableHdr { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Gain { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HFDampingDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HFDampingObstruction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float HFDampingOcclusion { get; set; }
	/// <summary>In Warsaw.</summary>
	float HFObstructionAmplitudeReduction { get; set; }
	/// <summary>In Havana.</summary>
	float MainSendGainDamping { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMixGroup> MixGroup { get; set; }
	/// <summary>In Havana.</summary>
	float ReverbSendGainDamping { get; set; }
}
