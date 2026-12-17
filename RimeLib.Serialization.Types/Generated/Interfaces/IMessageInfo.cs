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

/// <summary>MessageInfo, in Venice.</summary>
public interface IMessageInfo : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	uint MessageQueueSize { get; set; }
	/// <summary>In Venice.</summary>
	float NormalMessageTime { get; set; }
	/// <summary>In Venice.</summary>
	string RowTypeName { get; set; }
	/// <summary>In Venice.</summary>
	float ShortMessageTime { get; set; }
}
