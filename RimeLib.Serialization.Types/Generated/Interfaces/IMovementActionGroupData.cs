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

/// <summary>MovementActionGroupData, in Venice, Warsaw.</summary>
public interface IMovementActionGroupData : IMovementActionData
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IMovementActionData> Actions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RestartChildren { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RunSimultaneously { get; set; }
}
