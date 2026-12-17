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

/// <summary>ProcessorData, in Havana, Venice, Warsaw.</summary>
public interface IProcessorData : IDataContainer
{
	/// <summary>In Venice.</summary>
	Vec4 DefaultValues { get; set; }
	/// <summary>In Venice.</summary>
	bool Enable { get; set; }
	EmittableField EvaluatorInput { get; set; }
	CtrRef<IProcessorData> NextProcessor { get; set; }
	CtrRef<IEvaluatorData> Pre { get; set; }
}
