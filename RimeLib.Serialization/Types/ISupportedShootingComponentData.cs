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
	/// SupportedShootingComponentData, declared in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
	/// </remarks>
	public interface ISupportedShootingComponentData :
		IGameComponentData,
		IComponentData
	{
		/// <summary>
		/// The type of SupportedShootingComponentData.CommonData, which differs between games.
		/// </summary>
		/// <remarks>
		/// ISupportedShootingCommonData?: 'SupportedShootingCommonData' from Casablanca, Havana, Tunguska, Venice, Warsaw.<br/>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// </remarks>
		public union CommonDataUnion(ISupportedShootingCommonData?, IDataContainer?);

		/// <remarks>
		/// CommonData: 'SupportedShootingCommonData' in Casablanca, Havana, Tunguska, Venice, Warsaw, 'DataContainer' in MOHW.<br/>
		/// Flags: none in Casablanca, Havana, MOHW, Tunguska, Venice, Warsaw.<br/>
		/// </remarks>
		CommonDataUnion CommonData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExitActions: 'Int32[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<int> ExitActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
