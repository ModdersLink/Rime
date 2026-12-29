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
	/// ReinforceSquadActionData, declared in PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 15 in PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IReinforceSquadActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// ReinforceDuration: 'Float32' in PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: 60.0 in PVZGW1, Warsaw.<br/>
		/// </remarks>
		float ReinforceDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
