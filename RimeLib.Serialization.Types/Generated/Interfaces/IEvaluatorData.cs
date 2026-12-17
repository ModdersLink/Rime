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

/// <summary>EvaluatorData, in Havana, Venice, Warsaw.</summary>
public interface IEvaluatorData : IDataContainer
{
	/// <summary>In Venice.</summary>
	EmitterParameter EmitterParameter { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IEffectParameter> Parameter { get; set; }
}
