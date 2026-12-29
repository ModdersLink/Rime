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
	/// LinearMediaAssetDesc, declared in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface ILinearMediaAssetDesc :
		IAsset
	{
		/// <remarks>
		/// Resources: 'LinearMediaRuntimeResource[]' in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, Incom, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<ILinearMediaRuntimeResource> Resources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
