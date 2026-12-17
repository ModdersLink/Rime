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

/// <summary>AntiRollBar, in Havana, Venice, Warsaw.</summary>
public interface IAntiRollBar : IDataContainer
{
	float Stiffness { get; set; }
	float TorqueActivationLimit { get; set; }
}
