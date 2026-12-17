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

/// <summary>IntHubEntityData, in Havana, Venice, Warsaw.</summary>
public interface IIntHubEntityData : IEntityData
{
	int InputCount { get; set; }
	int InputSelect { get; set; }
	Realm Realm { get; set; }
}
