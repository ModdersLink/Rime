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

/// <summary>FlagAnimationBinding, in Havana.</summary>
public interface IFlagAnimationBinding : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	IAntRef IsCrouched { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef IsMoving { get; set; }
	/// <summary>In Havana.</summary>
	IAntRef IsSprinting { get; set; }
}
