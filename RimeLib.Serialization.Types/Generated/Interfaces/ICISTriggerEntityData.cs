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

/// <summary>CISTriggerEntityData, in Warsaw.</summary>
public interface ICISTriggerEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	int Input1 { get; set; }
	/// <summary>In Warsaw.</summary>
	int Input2 { get; set; }
	/// <summary>In Warsaw.</summary>
	int Input3 { get; set; }
	/// <summary>In Warsaw.</summary>
	int Input4 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Straight1 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Straight2 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Straight3 { get; set; }
	/// <summary>In Warsaw.</summary>
	bool Straight4 { get; set; }
}
