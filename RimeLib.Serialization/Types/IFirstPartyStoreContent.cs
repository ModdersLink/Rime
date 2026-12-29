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
	/// FirstPartyStoreContent, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IFirstPartyStoreContent :
		IAsset
	{
		/// <summary>
		/// The type of FirstPartyStoreContent.PS4, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPSFirstPartyContentConfig?: 'PSFirstPartyContentConfig' from Excalibur.<br/>
		/// IPS4FirstPartyContentConfig?: 'PS4FirstPartyContentConfig' from Roboto.<br/>
		/// </remarks>
		public union PS4Union(IPSFirstPartyContentConfig?, IPS4FirstPartyContentConfig?);

		/// <remarks>
		/// Origin: 'OriginFirstPartyContentConfig' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IOriginFirstPartyContentConfig? Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxOne: 'XboxFirstPartyContentConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IXboxFirstPartyContentConfig? XboxOne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentName: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string ContentName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS5: 'PSFirstPartyContentConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IPSFirstPartyContentConfig? PS5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxSeries: 'XboxFirstPartyContentConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IXboxFirstPartyContentConfig? XboxSeries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MetaData: 'FirstPartyContentMetaData' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IFirstPartyContentMetaData? MetaData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Store: 'FirstPartyStoreConfig' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IFirstPartyStoreConfig? Store
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS4: 'PSFirstPartyContentConfig' in Excalibur, 'PS4FirstPartyContentConfig' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		PS4Union PS4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ContentType: 'StoreContentType' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: -1 in Excalibur, Roboto.<br/>
		/// </remarks>
		StoreContentType ContentType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Xbox: 'XboxFirstPartyContentConfig' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IXboxFirstPartyContentConfig? Xbox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
