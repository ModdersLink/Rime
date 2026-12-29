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
	/// MapBasicPoiEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IMapBasicPoiEntityData :
		IMapInteractivePoiEntityData
	{
		/// <remarks>
		/// GameplayTags: 'GameplayTag[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameplayTag?> GameplayTags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
