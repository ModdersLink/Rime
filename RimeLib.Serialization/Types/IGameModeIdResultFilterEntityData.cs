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
	/// GameModeIdResultFilterEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGameModeIdResultFilterEntityData :
		IResultFilterEntityData
	{
		/// <remarks>
		/// FilterOperation: 'FilterOperation' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		FilterOperation FilterOperation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeIds: 'GameModeId[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameModeId?> GameModeIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
