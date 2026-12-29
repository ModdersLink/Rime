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
	/// GameModeInfoCategoryFilteredQueryEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGameModeInfoCategoryFilteredQueryEntityData :
		IGameModeInfoQueryEntityData
	{
		/// <remarks>
		/// Categories: 'GameModeCategory[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IGameModeCategory?> Categories
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MatchAnyCategory: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool MatchAnyCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
