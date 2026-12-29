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
	/// UICharacterSpawnPoint, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of UISpawnPointBase.SpawnPointType: 4 in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IUICharacterSpawnPoint :
		IUISpawnPointBase
	{
		/// <remarks>
		/// TransformSpace: 'TransformSpaceHandle' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		ITransformSpaceHandle TransformSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
