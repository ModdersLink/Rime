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

/// <summary>UISettingsItem, in Havana, Venice, Warsaw.</summary>
public interface IUISettingsItem : IEbxSerializable
{
	string NameSid { get; set; }
	CtrRef<IProfileOptionData> Setting { get; set; }
	UISettingSymbols StartEndSymbols { get; set; }
}
