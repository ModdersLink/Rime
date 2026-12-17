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

/// <summary>CoverPeekBinding, in Havana, Warsaw.</summary>
public interface ICoverPeekBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CanCoverPeek { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CanPeekLeft { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CanPeekOver { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CanPeekRight { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef CoverHeight1p { get; set; }
	/// <summary>In Warsaw.</summary>
	IAntRef WeaponDown { get; set; }
}
