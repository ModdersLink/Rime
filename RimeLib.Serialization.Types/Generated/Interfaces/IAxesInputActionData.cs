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

/// <summary>AxesInputActionData, in Havana, Venice, Warsaw.</summary>
public interface IAxesInputActionData : IInputActionData
{
	InputDeviceAxes Axis { get; set; }
	bool NormalizeInput { get; set; }
}
