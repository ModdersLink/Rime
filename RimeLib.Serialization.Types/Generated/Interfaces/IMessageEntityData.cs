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

/// <summary>MessageEntityData, in Havana, Venice, Warsaw.</summary>
public interface IMessageEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	List<IMessageLineData> AdditionalMessages { get; set; }
	/// <summary>In Venice.</summary>
	float DisplayTime { get; set; }
	bool Enabled { get; set; }
	/// <summary>In Venice.</summary>
	EntryInputActionEnum EntryInputAction { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IMessageEntityInfo> MessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	string MessageSid { get; set; }
	/// <summary>In Venice.</summary>
	UIMessageEntityType MessageType { get; set; }
}
