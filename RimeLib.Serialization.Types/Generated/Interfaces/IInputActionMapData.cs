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

/// <summary>InputActionMapData, in Havana, Venice, Warsaw.</summary>
public interface IInputActionMapData : IDataContainer
{
	RefArray<IInputActionsData> Actions { get; set; }
	string CopyKeyBindingsFrom { get; set; }
	InputActionMapPlatform PlatformSpecific { get; set; }
	InputActionMapSlot Slot { get; set; }
}
