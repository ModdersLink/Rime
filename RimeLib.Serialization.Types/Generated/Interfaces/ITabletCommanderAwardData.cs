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

/// <summary>TabletCommanderAwardData, in Warsaw.</summary>
public interface ITabletCommanderAwardData : IEbxSerializable
{
	/// <summary>In Warsaw.</summary>
	string AwardCode { get; set; }
	/// <summary>In Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Warsaw.</summary>
	byte Group { get; set; }
	/// <summary>In Warsaw.</summary>
	string ImageName { get; set; }
	/// <summary>In Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	float Score { get; set; }
	/// <summary>In Warsaw.</summary>
	uint TimesTakenCount { get; set; }
}
