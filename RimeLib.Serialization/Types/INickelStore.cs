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
	/// NickelStore, declared in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
	/// </remarks>
	public interface INickelStore :
		IDataContainer
	{
		/// <remarks>
		/// Items: 'NickelItem[]' in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// Flags: none in Excalibur, Incom, PVZGW2, PVZGW3, Roboto, Talladega.<br/>
		/// </remarks>
		IList<INickelItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
