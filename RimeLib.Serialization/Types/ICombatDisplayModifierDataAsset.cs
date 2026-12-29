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
	/// CombatDisplayModifierDataAsset, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICombatDisplayModifierDataAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SubsystemPrioList: 'CombatDisplaySystemModifierDefinition[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICombatDisplaySystemModifierDefinition> SubsystemPrioList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BuffList: 'CombatDisplayModifierDefinition[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICombatDisplayModifierDefinition> BuffList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebuffList: 'CombatDisplayModifierDefinition[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ICombatDisplayModifierDefinition> DebuffList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
