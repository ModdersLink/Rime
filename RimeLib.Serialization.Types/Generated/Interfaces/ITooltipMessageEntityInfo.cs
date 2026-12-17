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

/// <summary>TooltipMessageEntityInfo, in Havana, Warsaw.</summary>
public interface ITooltipMessageEntityInfo : IMessageEntityInfo
{
	/// <summary>In Havana, Warsaw.</summary>
	List<IMessageLineData> AdditionalMessages { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int EntryInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MessageSid { get; set; }
}
