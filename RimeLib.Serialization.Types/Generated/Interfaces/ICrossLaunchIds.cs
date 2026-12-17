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

/// <summary>CrossLaunchIds, in Warsaw.</summary>
public interface ICrossLaunchIds : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string MasterTitleId { get; set; }
	/// <summary>In Warsaw.</summary>
	string MultiplayerId { get; set; }
	/// <summary>In Warsaw.</summary>
	string Ps4EUId { get; set; }
	/// <summary>In Warsaw.</summary>
	string Ps4JPId { get; set; }
	/// <summary>In Warsaw.</summary>
	string Ps4NAId { get; set; }
	/// <summary>In Warsaw.</summary>
	string XboxOneId { get; set; }
}
