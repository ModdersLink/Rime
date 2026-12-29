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
	/// VideoOptionsScreens, declared in Incom, Pamplona, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IVideoOptionsScreens :
		IDataContainer
	{
		/// <remarks>
		/// Screens: 'VideoOptionsScreen[]' in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Pamplona, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IVideoOptionsScreen?> Screens
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
