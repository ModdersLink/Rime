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

/// <summary>WorldPartData, in Havana, Venice, Warsaw.</summary>
public interface IWorldPartData : IPrefabBlueprint
{
	bool Enabled { get; set; }
	GUID HackToSolveRealTimeTweakingIssue { get; set; }
	bool UseDeferredEntityCreation { get; set; }
}
