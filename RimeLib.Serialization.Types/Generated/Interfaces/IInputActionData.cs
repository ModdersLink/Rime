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

/// <summary>InputActionData, in Havana, Venice, Warsaw.</summary>
public interface IInputActionData : IDataContainer
{
	bool IsAnalog { get; set; }
	bool NegateValue { get; set; }
}
