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

/// <summary>PadInputActionData, in Havana, Venice, Warsaw.</summary>
public interface IPadInputActionData : IAxesInputActionData
{
	InputDevicePadButtons Button { get; set; }
	InputDevicePadButtons PS3AlternativeButton { get; set; }
	InputDevicePOVs Pov { get; set; }
	bool UseSquareInput { get; set; }
}
