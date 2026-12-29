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
	/// ChildCharacterSpawnComponentData, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IChildCharacterSpawnComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// SpawnAssets: 'BeyondBlueprintSpawnAsset[]' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IList<IBeyondBlueprintSpawnAsset?> SpawnAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
