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

/// <summary>LoggingEntityData, in Venice, Warsaw.</summary>
public interface ILoggingEntityData : IEntityData
{
	/// <summary>In Venice, Warsaw.</summary>
	bool BoolValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float FloatValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	int IntValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<string> Strings { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	LinearTransform TransformValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec2 Vec2Value { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	Vec3 Vec3Value { get; set; }
}
