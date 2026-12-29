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
	/// DiceAIAgentDataOverrideEntityData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IDiceAIAgentDataOverrideEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of DiceAIAgentDataOverrideEntityData.overrideData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAIDefaultData?: 'AIDefaultData' from Glacier.<br/>
		/// IAsset?: 'Asset' from Kingston.<br/>
		/// </remarks>
		public union overrideDataUnion(IAIDefaultData?, IAsset?);

		/// <remarks>
		/// OverrideDatas: 'AIDefaultData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIDefaultData?> OverrideDatas
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// overrideData: 'AIDefaultData' in Glacier, 'Asset' in Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		overrideDataUnion overrideData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
