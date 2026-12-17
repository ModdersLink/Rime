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

/// <summary>DebugValueInput, in Venice, Warsaw.</summary>
public interface IDebugValueInput : IAudioGraphNodePortGroup
{
	/// <summary>In Venice, Warsaw.</summary>
	float Max { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Min { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	DebugRenderType RenderType { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort V { get; set; }
}
