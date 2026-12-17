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

/// <summary>TextUnlockPartData, in Venice, Warsaw.</summary>
public interface ITextUnlockPartData : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IObjectBlueprint> MeshBlueprint { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ShaderNodeName { get; set; }
}
