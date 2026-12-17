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

/// <summary>PropertyProfileEntityData, in Warsaw.</summary>
public interface IPropertyProfileEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	bool InBool { get; set; }
	/// <summary>In Warsaw.</summary>
	float InFloat { get; set; }
	/// <summary>In Warsaw.</summary>
	int InInt { get; set; }
	/// <summary>In Warsaw.</summary>
	LinearTransform InTransform { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec3 InVec3 { get; set; }
	/// <summary>In Warsaw.</summary>
	Vec4 InVec4 { get; set; }
	/// <summary>In Warsaw.</summary>
	string TimerName { get; set; }
}
