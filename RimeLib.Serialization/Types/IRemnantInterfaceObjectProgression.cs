///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// RemnantInterfaceObjectProgression, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IRemnantInterfaceObjectProgression :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ProgressionGroupList: 'SkillGroup[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISkillGroup> ProgressionGroupList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionCostPerRank: 'SkillCost[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ISkillCost> ProgressionCostPerRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
