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

/// <summary>BFTargetEvaluatorComponentData, in Venice.</summary>
public interface IBFTargetEvaluatorComponentData : ITargetEvaluatorComponentData
{
	/// <summary>In Venice.</summary>
	CtrRef<ITargetEvaluationConstantData> Settings { get; set; }
}
