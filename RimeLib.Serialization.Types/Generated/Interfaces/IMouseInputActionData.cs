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

/// <summary>MouseInputActionData, in Havana, Venice, Warsaw.</summary>
public interface IMouseInputActionData : IAxesInputActionData
{
	InputDeviceMouseButtons Button { get; set; }
	bool RememberExcessInput { get; set; }
	bool ScaleScrollWheelAxisInput { get; set; }
	bool SimulateJoystickAxis { get; set; }
}
