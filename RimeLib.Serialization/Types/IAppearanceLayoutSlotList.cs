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
	/// AppearanceLayoutSlotList, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Morrison.<br/>
	/// </remarks>
	public interface IAppearanceLayoutSlotList :
		IAppearanceLayoutSlotBase
	{
		/// <remarks>
		/// Choices: 'AppearanceItemData[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<IAppearanceItemData?> Choices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
