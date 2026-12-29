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
	/// LevelReportingAsset, declared in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface ILevelReportingAsset :
		IAsset
	{
		/// <summary>
		/// The type of LevelReportingAsset.BuiltLevels, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;Guid&gt;: 'Guid[]' from Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark.<br/>
		/// IList&lt;ILevelDescriptionAsset?&gt;: 'LevelDescriptionAsset[]' from DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw.<br/>
		/// IList&lt;IDataContainer?&gt;: 'DataContainer[]' from MOHW.<br/>
		/// </remarks>
		public union BuiltLevelsUnion(IList<Guid>, IList<ILevelDescriptionAsset?>, IList<IDataContainer?>);

		/// <remarks>
		/// BuiltLevels: 'Guid[]' in Casablanca, Contact, Genesis, Incom, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Walrus, Whiteshark, 'LevelDescriptionAsset[]' in DAI, Havana, Jupiter, NFS12, PVZGW1, Venice, Warsaw, 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Havana, Incom, Jupiter, MOHW, NFS12, PVZGW1, PVZGW2, PVZGW3, Pamplona, Roboto, Talladega, Tunguska, Venice, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		BuiltLevelsUnion BuiltLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
