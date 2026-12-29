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
	/// PlanetInformationAsset, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPlanetInformationAsset :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of PlanetInformationAsset.PlanetName, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringId?: 'LocalizedStringId' from Incom, Walrus.<br/>
		/// string: 'CString' from Whiteshark.<br/>
		/// </remarks>
		public union PlanetNameUnion(ILocalizedStringId?, string);

		/// <remarks>
		/// Key: 'CString' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: "" in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		string Key
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanetName: 'LocalizedStringId' in Incom, Walrus, 'CString' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, LayoutImmutable in Whiteshark.<br/>
		/// Default: "" in Whiteshark.<br/>
		/// </remarks>
		PlanetNameUnion PlanetName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlanetIndex: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int PlanetIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
