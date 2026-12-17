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

/// <summary>VoiceOverLogicFlow, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverLogicFlow : IDataContainer
{
	CtrRef<IVoiceOverGroup> Group { get; set; }
	RefArray<IVoiceOverValue> Locals { get; set; }
	string Name { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IVoiceOverLogicAsset> Owner { get; set; }
	RefArray<IVoiceOverEventNode> Roots { get; set; }
}
