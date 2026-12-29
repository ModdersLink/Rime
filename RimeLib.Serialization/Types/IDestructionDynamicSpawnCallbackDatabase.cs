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
	/// DestructionDynamicSpawnCallbackDatabase, declared in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IDestructionDynamicSpawnCallbackDatabase :
		IAsset
	{
		/// <remarks>
		/// Description: 'CString' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: "Destruction Dynamic Spawn Callback Database" in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// </remarks>
		string Description
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpawnCallbacks: 'DynamicSpawnCallbackDatabaseItem[]' in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		IList<IDynamicSpawnCallbackDatabaseItem?> SpawnCallbacks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
