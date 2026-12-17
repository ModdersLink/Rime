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

/// <summary>InterruptFlow, in Venice, Warsaw.</summary>
public interface IInterruptFlow : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	UIInterruptID interruptEnum { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<IUIGraphAsset> interruptFlow { get; set; }
}
