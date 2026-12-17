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

/// <summary>DebugEventInput, in Venice, Warsaw.</summary>
public interface IDebugEventInput : IAudioGraphNodePortGroup
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort E { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RequireTriggeredAndSet { get; set; }
}
