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

/// <summary>PlatformScalableBool, in Warsaw.</summary>
public interface IPlatformScalableBool : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	bool Default { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Gen4a { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Gen4b { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Ps3 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Xenon { get; set; }
}
