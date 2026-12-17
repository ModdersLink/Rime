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

/// <summary>IKComponentData, in Venice, Warsaw.</summary>
public interface IIKComponentData : IComponentData
{
	/// <summary>In Venice, Warsaw.</summary>
	IHIKData IKData { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IKEffectorEnum IKEffector { get; set; }
}
