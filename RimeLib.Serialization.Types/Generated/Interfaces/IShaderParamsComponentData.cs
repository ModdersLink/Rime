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

/// <summary>ShaderParamsComponentData, in Havana, Venice, Warsaw.</summary>
public interface IShaderParamsComponentData : IComponentData
{
	string ParameterName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<uint> PropertyOverrideMasks { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PropertyOverrides { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	Vec4 Value { get; set; }
}
