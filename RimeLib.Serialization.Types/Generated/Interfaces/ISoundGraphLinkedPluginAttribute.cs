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

/// <summary>SoundGraphLinkedPluginAttribute, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphLinkedPluginAttribute : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool AllowExtremeValues { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<IAudioGraphNodeData> Node { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ushort NodeIndexAndFlags { get; set; }
	/// <summary>In Venice.</summary>
	ISoundGraphPluginRef Plugin { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte PluginIndex { get; set; }
	/// <summary>In Venice.</summary>
	IAudioGraphNodePort Port { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float UnconnectedValue { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	ushort ValueIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte VoiceIndex { get; set; }
}
