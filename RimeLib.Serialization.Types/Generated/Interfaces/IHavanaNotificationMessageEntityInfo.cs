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

/// <summary>HavanaNotificationMessageEntityInfo, in Havana.</summary>
public interface IHavanaNotificationMessageEntityInfo : INotificationMessageEntityInfo
{
	/// <summary>In Havana.</summary>
	UIAnalogStickIconDirectionHint AnalogStickDirectionHint { get; set; }
	/// <summary>In Havana.</summary>
	UIAnalogStickIconDirectionHint AnalogStickDirectionHint2 { get; set; }
	/// <summary>In Havana.</summary>
	int IconInputAction { get; set; }
	/// <summary>In Havana.</summary>
	int IconInputAction2 { get; set; }
	/// <summary>In Havana.</summary>
	string Message2Sid { get; set; }
	/// <summary>In Havana.</summary>
	bool NeedsBigMessageRights { get; set; }
	/// <summary>In Havana.</summary>
	bool NeverFade { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowNegatedInputAction { get; set; }
	/// <summary>In Havana.</summary>
	bool ShowNegatedInputAction2 { get; set; }
}
