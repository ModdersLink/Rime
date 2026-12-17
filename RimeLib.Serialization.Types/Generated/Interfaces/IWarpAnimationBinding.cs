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

/// <summary>WarpAnimationBinding, in Havana, Venice, Warsaw.</summary>
public interface IWarpAnimationBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef AttachToAnimatableInstanceId { get; set; }
	IAntRef ConnectJointGroup { get; set; }
	IAntRef ConnectJointWeight { get; set; }
	IAntRef DisableCulling { get; set; }
	IAntRef EnableAlign { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef JoinAttachment { get; set; }
	IAntRef TranslationYWarpTolerance { get; set; }
}
