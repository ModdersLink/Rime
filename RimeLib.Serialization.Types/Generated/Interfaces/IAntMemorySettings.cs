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

/// <summary>AntMemorySettings, in Venice, Warsaw.</summary>
public interface IAntMemorySettings : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolChooserControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolClipControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolLayersControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolLoopingControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolStateflowControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolStateflowNodeControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolTransitionControllers { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int RTPoolTransparentControllers { get; set; }
}
