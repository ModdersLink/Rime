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

/// <summary>UIReputationCompData, in Havana.</summary>
public interface IUIReputationCompData : IUIComponentData
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCopEnforcerMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCopMechanicMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCopOperatorMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCopProfessionalMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCrimEnforcerMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCrimMechanicMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCrimOperatorMaxLevelMessageInfo { get; set; }
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> ReputationCrimProfessionalMaxLevelMessageInfo { get; set; }
}
