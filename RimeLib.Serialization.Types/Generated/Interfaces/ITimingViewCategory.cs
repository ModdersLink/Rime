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

/// <summary>TimingViewCategory, in Venice.</summary>
public interface ITimingViewCategory : IDataContainer
{
	/// <summary>In Venice.</summary>
	string CategoryName { get; set; }
	/// <summary>In Venice.</summary>
	float CpuBudget { get; set; }
	/// <summary>In Venice.</summary>
	float GpuBudget { get; set; }
	/// <summary>In Venice.</summary>
	List<string> Keywords { get; set; }
	/// <summary>In Venice.</summary>
	float SpuBudget { get; set; }
}
