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

/// <summary>VuMeterNodeData, in Havana, Warsaw.</summary>
public interface IVuMeterNodeData : IAudioGraphNodeData
{
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Center { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Efficiency { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort FrontLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort FrontRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort In { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Lfe { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	VuMeterMode Mode { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort RearLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort RearRight { get; set; }
}
