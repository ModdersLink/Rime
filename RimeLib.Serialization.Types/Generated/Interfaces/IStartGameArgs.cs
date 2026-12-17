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

/// <summary>StartGameArgs, in Warsaw.</summary>
public interface IStartGameArgs : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string GameArguments { get; set; }
	/// <summary>In Warsaw.</summary>
	ICrossLaunchIds Ids { get; set; }
}
