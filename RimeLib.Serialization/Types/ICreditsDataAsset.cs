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
	/// CreditsDataAsset, declared in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ICreditsDataAsset :
		IAsset
	{
		/// <remarks>
		/// Sections: 'CreditsSection[]' in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// Flags: none in Beyond, Incom, Morrison, Pamplona, Talladega, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ICreditsSection?> Sections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Textures: 'CreditsTextureMapping[]' in Pamplona, Whiteshark.<br/>
		/// Flags: none in Pamplona, Whiteshark.<br/>
		/// </remarks>
		IList<ICreditsTextureMapping> Textures
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
