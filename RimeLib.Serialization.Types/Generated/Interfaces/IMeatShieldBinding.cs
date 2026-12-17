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

/// <summary>MeatShieldBinding, in Havana.</summary>
public interface IMeatShieldBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef HandsUpForTensionTime { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef MeatShieldActive { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef MeatShieldDrop { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef MeatShieldPistolWhip { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef MeatShieldTimedOut { get; set; }
}
