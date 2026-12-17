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

/// <summary>TabletCommanderAssignmentMessage, in Warsaw.</summary>
public interface ITabletCommanderAssignmentMessage : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	ITabletCommanderAssignment Assignment { get; set; }
}
