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

/// <summary>AntRefInfo, in Warsaw.</summary>
public interface IAntRefInfo : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	IAntRef AntRef { get; set; }
	/// <summary>In Warsaw.</summary>
	GUID FrostbitePartition { get; set; }
}
