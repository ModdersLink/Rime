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
	/// ParaDropActionData, declared in Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Tunguska, Warsaw.<br/>
	/// Default of CommanderActionBaseData.ActionType: 16 in Tunguska, 19 in Warsaw.<br/>
	/// </remarks>
	public interface IParaDropActionData :
		ICommanderActionBaseData
	{
		/// <remarks>
		/// ParaDropPrefabBlueprint: 'PrefabBlueprint' in Tunguska, Warsaw.<br/>
		/// Flags: none in Tunguska, Warsaw.<br/>
		/// </remarks>
		IPrefabBlueprint? ParaDropPrefabBlueprint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
