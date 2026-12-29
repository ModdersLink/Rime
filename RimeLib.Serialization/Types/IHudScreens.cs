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
	/// HudScreens, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IHudScreens :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// GroupHash: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int GroupHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Screens: 'HudScreen[]' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IHudScreen?> Screens
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
