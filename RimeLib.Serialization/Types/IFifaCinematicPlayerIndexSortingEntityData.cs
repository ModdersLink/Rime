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
	/// FifaCinematicPlayerIndexSortingEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaCinematicPlayerIndexSortingEntityData :
		IEntityData
	{
		/// <remarks>
		/// SortIndexAsset: 'CinematicPlayerIndexSortAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		ICinematicPlayerIndexSortAsset? SortIndexAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerList: 'PlayerDataWrapper' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPlayerDataWrapper? PlayerList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PTWIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: -1 in FC25.<br/>
		/// </remarks>
		int PTWIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
