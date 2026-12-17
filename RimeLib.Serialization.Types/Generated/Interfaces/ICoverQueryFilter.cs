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

/// <summary>CoverQueryFilter, in Havana, Warsaw.</summary>
public interface ICoverQueryFilter : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool CrouchCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LeftBlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool LeftNotBlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool MediumCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool OpenDirectionalCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ProneCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RightBlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RightNotBlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool StandCovers { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TopBlocked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TopNotBlocked { get; set; }
}
