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

/// <summary>BFCoverZone, in Havana, Warsaw.</summary>
public interface IBFCoverZone : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool AllowProjectileFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool AlwaysRequestCover { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float CloseDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FarDistance { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float FirstAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Flanked { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ForceOutFiring { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Out { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Over { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Peek { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RequestCoverIfUnderFire { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float SecondAngle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SuppressedByEnemyBullets { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool TriggerFlanked { get; set; }
}
