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
	/// WebBrowserLocalURLAsset, declared in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWebBrowserLocalURLAsset :
		IAsset
	{
		/// <remarks>
		/// LocalPath: 'CString' in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: "" in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		string LocalPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// File: 'RawFileDataAsset' in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, FC25, Genesis, Havana, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IRawFileDataAsset? File
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
