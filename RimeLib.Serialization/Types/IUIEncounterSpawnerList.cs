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
	/// UIEncounterSpawnerList, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIEncounterSpawnerList :
		IDataContainer
	{
		/// <remarks>
		/// Items: 'UIEncounterSpawnerListItem[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IUIEncounterSpawnerListItem?> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
