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

/// <summary>PlayerData, in Havana, Venice, Warsaw.</summary>
public interface IPlayerData : IAsset
{
	CtrRef<IEntryInputActionMapsData> InputConceptDefinition { get; set; }
	CtrRef<IInputActionMappingsData> InputMapping { get; set; }
	CtrRef<IPlayerViewData> PlayerView { get; set; }
}
