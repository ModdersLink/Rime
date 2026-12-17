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

/// <summary>ShieldComponentData, in Warsaw.</summary>
public interface IShieldComponentData : IGameComponentData
{
	/// <summary>In Warsaw.</summary>
	bool IgnoreFriendlyProjectiles { get; set; }
	/// <summary>In Warsaw.</summary>
	bool IgnoreOutgoingProjectiles { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Render { get; set; }
}
