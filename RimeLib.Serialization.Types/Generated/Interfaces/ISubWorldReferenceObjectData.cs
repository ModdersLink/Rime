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

/// <summary>SubWorldReferenceObjectData, in Havana, Venice, Warsaw.</summary>
public interface ISubWorldReferenceObjectData : IReferenceObjectData
{
	bool AutoLoad { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IBundleHeapInfo BundleHeap { get; set; }
	string BundleName { get; set; }
	CtrRef<ISubWorldInclusionSettings> InclusionSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4aSubLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool IsGen4bSubLevel { get; set; }
	bool IsPs3SubLevel { get; set; }
	bool IsWin32SubLevel { get; set; }
	bool IsXenonSubLevel { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> PreloadedBundleNames { get; set; }
}
