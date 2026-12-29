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
	/// FirstPartyStoreConfig, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IFirstPartyStoreConfig :
		IAsset
	{
		/// <summary>
		/// The type of FirstPartyStoreConfig.PS4, which differs between games.
		/// </summary>
		/// <remarks>
		/// IPSStoreConfig?: 'PSStoreConfig' from Excalibur.<br/>
		/// IPS4StoreConfig?: 'PS4StoreConfig' from Roboto.<br/>
		/// </remarks>
		public union PS4Union(IPSStoreConfig?, IPS4StoreConfig?);

		/// <remarks>
		/// Origin: 'OriginStoreConfig' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IOriginStoreConfig? Origin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS5: 'PSStoreConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IPSStoreConfig? PS5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxSeries: 'XboxStoreConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IXboxStoreConfig? XboxSeries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameName: 'CString' in Excalibur, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: "" in Excalibur, Roboto.<br/>
		/// </remarks>
		string GameName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// XboxOne: 'XboxStoreConfig' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IXboxStoreConfig? XboxOne
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PS4: 'PSStoreConfig' in Excalibur, 'PS4StoreConfig' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		PS4Union PS4
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Xbox: 'XboxStoreConfig' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IXboxStoreConfig? Xbox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
