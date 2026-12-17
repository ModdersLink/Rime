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

/// <summary>IntUnlockValuePair, in Havana, Venice, Warsaw.</summary>
public interface IIntUnlockValuePair : IUnlockValuePair
{
	int DefaultValue { get; set; }
	int UnlockedValue { get; set; }
}
