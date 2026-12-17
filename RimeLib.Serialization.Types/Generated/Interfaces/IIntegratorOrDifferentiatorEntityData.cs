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

/// <summary>IntegratorOrDifferentiatorEntityData, in Havana, Venice, Warsaw.</summary>
public interface IIntegratorOrDifferentiatorEntityData : IEntityData
{
	bool Bounded { get; set; }
	float Input { get; set; }
	float MaxValue { get; set; }
	float MinValue { get; set; }
	Realm Realm { get; set; }
	float StartValue { get; set; }
	EntityUpdateOrder UpdatePass { get; set; }
}
