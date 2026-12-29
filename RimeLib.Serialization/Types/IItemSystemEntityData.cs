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
	/// ItemSystemEntityData, declared in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
	/// </remarks>
	public interface IItemSystemEntityData :
		IEntityData,
		IUpdateableEntityData
	{
		/// <summary>
		/// The type of ItemSystemEntityData.SystemData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IItemSystemData?: 'ItemSystemData' from Beyond, Excalibur, Madden25, Madden26, Roboto, Talladega.<br/>
		/// IItemSystemDataCollection?: 'ItemSystemDataCollection' from Genesis.<br/>
		/// </remarks>
		public union SystemDataUnion(IItemSystemData?, IItemSystemDataCollection?);

		/// <remarks>
		/// SystemData: 'ItemSystemData' in Beyond, Excalibur, Madden25, Madden26, Roboto, Talladega, 'ItemSystemDataCollection' in Genesis.<br/>
		/// Flags: none in Beyond, Excalibur, Genesis, Madden25, Madden26, Roboto, Talladega.<br/>
		/// </remarks>
		SystemDataUnion SystemData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
