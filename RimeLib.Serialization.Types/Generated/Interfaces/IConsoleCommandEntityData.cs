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

/// <summary>ConsoleCommandEntityData, in Havana, Venice, Warsaw.</summary>
public interface IConsoleCommandEntityData : IEntityData
{
	List<string> Commands { get; set; }
	Realm Realm { get; set; }
}
