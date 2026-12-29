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
	/// StateMachineBlueprintLifetimeComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IStateMachineBlueprintLifetimeComponentData :
		IBlueprintLifetimeComponentBaseData,
		IGameComponentData
	{
		/// <remarks>
		/// StateIds: 'Int32[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<int> StateIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StateMachineDeclaration: 'StateMachineDeclaration' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IStateMachineDeclaration? StateMachineDeclaration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
