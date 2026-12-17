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

/// <summary>EventConnection, in Havana, Venice, Warsaw.</summary>
public interface IEventConnection : IEbxSerializable
{
	CtrRef<IDataContainer> Source { get; set; }
	IEventSpec SourceEvent { get; set; }
	CtrRef<IDataContainer> Target { get; set; }
	IEventSpec TargetEvent { get; set; }
	EventConnectionTargetType TargetType { get; set; }
}
