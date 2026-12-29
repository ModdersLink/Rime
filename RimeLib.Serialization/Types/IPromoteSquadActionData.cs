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
	/// PromoteSquadActionData, declared in PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 6 in PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface IPromoteSquadActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// ScoreAmount: 'Int32' in PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, Warsaw.<br/>
		/// Default: 10 in PVZGW1, Warsaw.<br/>
		/// </remarks>
		int ScoreAmount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
