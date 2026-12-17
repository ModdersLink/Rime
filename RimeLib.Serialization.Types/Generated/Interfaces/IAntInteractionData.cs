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

/// <summary>AntInteractionData, in Venice.</summary>
public interface IAntInteractionData : IGameEntityData
{
	/// <summary>In Venice.</summary>
	IAntInteractionBinding AntBindings { get; set; }
}
