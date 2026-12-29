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
	/// Ufo, declared in Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26, Morrison.<br/>
	/// </remarks>
	public interface IUfo :
		IAsset
	{
		/// <remarks>
		/// UfoNodeBindingList: 'UfoNodeBinding[]' in Madden26, Morrison.<br/>
		/// Flags: none in Madden26, Morrison.<br/>
		/// </remarks>
		IList<IUfoNodeBinding?> UfoNodeBindingList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputEventPrefabList: 'LogicPrefabBlueprint[]' in Madden26, Morrison.<br/>
		/// Flags: none in Madden26, Morrison.<br/>
		/// </remarks>
		IList<ILogicPrefabBlueprint?> OutputEventPrefabList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UfoSoundInterfaceList: 'UfoSoundInterface[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IUfoSoundInterface?> UfoSoundInterfaceList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UfoEventDataList: 'UfoEventData[]' in Madden26, Morrison.<br/>
		/// Flags: none in Madden26, Morrison.<br/>
		/// </remarks>
		IList<IUfoEventData?> UfoEventDataList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
