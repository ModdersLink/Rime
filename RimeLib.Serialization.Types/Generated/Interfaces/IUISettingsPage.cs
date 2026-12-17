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

/// <summary>UISettingsPage, in Havana, Venice, Warsaw.</summary>
public interface IUISettingsPage : IEbxSerializable
{
	string NameSid { get; set; }
	List<IUISettingsGroup> SettingsGroups { get; set; }
}
