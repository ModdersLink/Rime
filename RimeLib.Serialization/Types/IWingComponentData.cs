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
	/// WingComponentData, declared in Casablanca, Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IWingComponentData :
		IBoneComponentData,
		IPartComponentData
	{
		/// <summary>
		/// The type of WingComponentData.Config, which differs between games.
		/// </summary>
		/// <remarks>
		/// IWingPhysicsData?: 'WingPhysicsData' from Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union ConfigUnion(IWingPhysicsData?, IDataContainer?);

		/// <remarks>
		/// ConfigList: 'WingPhysicsData[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IWingPhysicsData?> ConfigList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseAlternateConfig: 'Int32' in Casablanca, Pamplona, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Pamplona, Tunguska.<br/>
		/// Default: -1 in Casablanca, Pamplona, Tunguska.<br/>
		/// </remarks>
		int UseAlternateConfig
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Config: 'WingPhysicsData' in Contact, DAI, Havana, Incom, Jupiter, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Contact, DAI, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, Pamplona, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		ConfigUnion Config
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AlternateConfigs: 'WingPhysicsData[]' in Pamplona, Tunguska.<br/>
		/// Flags: none in Pamplona, Tunguska.<br/>
		/// </remarks>
		IList<IWingPhysicsData?> AlternateConfigs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
