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

/// <summary>SoundGraphPluginConnection, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphPluginConnection : IEbxSerializable
{
	CtrRef<ISoundBusData> Bus { get; set; }
	SoundGraphPluginConnectionType ConnectionType { get; set; }
	List<ISoundGraphPluginConnectionParam> Parameters { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte PluginIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	byte SignalIndex { get; set; }
}
