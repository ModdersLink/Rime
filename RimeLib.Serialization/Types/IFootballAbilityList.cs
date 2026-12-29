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
	/// FootballAbilityList, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IFootballAbilityList :
		IAsset
	{
		/// <remarks>
		/// StringAbilityMapItems: 'StringAbilityMapItem[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IStringAbilityMapItem> StringAbilityMapItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MasterAbilityList: 'AbilityItem[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IAbilityItem> MasterAbilityList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinkedDSub: 'DetachedSubWorldData' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IDetachedSubWorldData? LinkedDSub
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
