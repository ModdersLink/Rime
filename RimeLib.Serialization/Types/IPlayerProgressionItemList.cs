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
	/// PlayerProgressionItemList, declared in Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden26.<br/>
	/// </remarks>
	public interface IPlayerProgressionItemList :
		IDataContainer
	{
		/// <remarks>
		/// ProgressionItemList: 'PlayerProgressionItem[]' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IList<IPlayerProgressionItem?> ProgressionItemList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
