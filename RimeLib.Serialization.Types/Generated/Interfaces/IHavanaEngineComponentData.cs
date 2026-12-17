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

/// <summary>HavanaEngineComponentData, in Havana.</summary>
public interface IHavanaEngineComponentData : IEngineComponentData, IGameComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AmbienceSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> AudioDistanceTuning { get; set; }
	/// <summary>In Havana.</summary>
	bool BoostEnabled { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ChainSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ChassisSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> CollisionSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> DrivetrainSound { get; set; }
	/// <summary>In Havana.</summary>
	List<uint> EngineOutputs { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> EngineSound { get; set; }
	/// <summary>In Havana.</summary>
	float IGCDistanceCurve { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> InductionSound { get; set; }
	/// <summary>In Havana.</summary>
	bool IsOpenCab { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SkidsLeftSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SkidsRightSound { get; set; }
	/// <summary>In Havana.</summary>
	List<IAudioNamePatchPair> SoundEvents { get; set; }
	/// <summary>In Havana.</summary>
	List<IAudioNamePatchPair> SoundOutputs { get; set; }
	/// <summary>In Havana.</summary>
	List<IAudioNamePatchPair> SoundPropertyFloats { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> SputtersSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WaterSound { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> WindowSound { get; set; }
}
