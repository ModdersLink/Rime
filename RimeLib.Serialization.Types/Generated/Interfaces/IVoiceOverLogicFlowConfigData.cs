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

/// <summary>VoiceOverLogicFlowConfigData, in Havana, Warsaw.</summary>
public interface IVoiceOverLogicFlowConfigData : IDataContainer
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverLogicFlow> Flow { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverGroup> Group { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverValue> Locals { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverNodeConfigData> NodeConfigs { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverLogicAsset> Owner { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IVoiceOverEventNodeConfigData> Roots { get; set; }
}
