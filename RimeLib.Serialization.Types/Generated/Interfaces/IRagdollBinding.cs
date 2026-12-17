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

/// <summary>RagdollBinding, in Havana, Venice, Warsaw.</summary>
public interface IRagdollBinding : IEbxSerializable
{
	IAntRef RagdollActiveTime { get; set; }
	IAntRef RagdollBlend { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef RagdollBlendEarly { get; set; }
	IAntRef RagdollForceBlendDisabled { get; set; }
	IAntRef RagdollFullyBlendedIn { get; set; }
	IAntRef RagdollOnBack { get; set; }
}
