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
	/// RaceVehicleInterfaceData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleInterfaceData :
		IBaseInterfaceData
	{
		/// <summary>
		/// The type of RaceVehicleInterfaceData.DefaultVehicle, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur.<br/>
		/// IItemData?: 'ItemData' from Roboto.<br/>
		/// </remarks>
		public union DefaultVehicleUnion(IGstItemData?, IItemData?);

		/// <summary>
		/// The type of RaceVehicleInterfaceData.DefaultVehicleTemplate, which differs between games.
		/// </summary>
		/// <remarks>
		/// IGstItemData?: 'GstItemData' from Excalibur.<br/>
		/// IItemData?: 'ItemData' from Roboto.<br/>
		/// </remarks>
		public union DefaultVehicleTemplateUnion(IGstItemData?, IItemData?);

		/// <remarks>
		/// DefaultVehicle: 'GstItemData' in Excalibur, 'ItemData' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		DefaultVehicleUnion DefaultVehicle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultVehicleTemplate: 'GstItemData' in Excalibur, 'ItemData' in Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		DefaultVehicleTemplateUnion DefaultVehicleTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
